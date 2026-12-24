using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Worker.Api;
using GuiaSimRacing.Worker.Collectors;
using GuiaSimRacing.Worker.Settings;
using Microsoft.Extensions.Options;

namespace GuiaSimRacing.Worker;

/// <summary>Uma rodada da coleta: lê os anúncios ativos e grava o preço de cada um.</summary>
public class PriceCollection
{
    private readonly GuiaApiClient _api;
    private readonly IReadOnlyList<IPriceCollector> _collectors;
    private readonly CollectionSettings _settings;
    private readonly ILogger<PriceCollection> _logger;

    public PriceCollection(
        GuiaApiClient api,
        IEnumerable<IPriceCollector> collectors,
        IOptions<CollectionSettings> settings,
        ILogger<PriceCollection> logger)
    {
        _api = api;
        _collectors = collectors.ToList();
        _settings = settings.Value;
        _logger = logger;
    }

    /// <param name="onlyDue">false coleta tudo agora, sem olhar quando foi a última coleta.</param>
    public async Task Run(bool onlyDue, CancellationToken cancellationToken)
    {
        var listings = await _api.GetActiveListings(cancellationToken);
        var limit = DateTime.UtcNow.AddHours(-_settings.IntervalHours);

        // Loja sem coletor fica de fora: os preços dela continuam sendo lançados à mão.
        var groups = listings
            .Where(listing => onlyDue == false || IsDue(listing, limit))
            .Select(listing => (Listing: listing, Url: ToUri(listing.Url)))
            .Where(item => item.Url is not null)
            .Select(item => (item.Listing, Url: item.Url!, Collector: _collectors.FirstOrDefault(collector => collector.CanCollect(item.Url!))))
            .Where(item => item.Collector is not null)
            .GroupBy(item => item.Collector!);

        foreach (var group in groups)
        {
            try
            {
                foreach (var (listing, url, collector) in group)
                {
                    try
                    {
                        await Collect(listing, url, collector!, cancellationToken);
                    }
                    catch (HttpRequestException exception) when (exception.StatusCode is not null)
                    {
                        // A API recusou este anúncio (ex.: foi excluído no meio da rodada); os outros seguem.
                        _logger.LogError("{Url}: {Message}", listing.Url, exception.Message);
                    }

                    await Task.Delay(TimeSpan.FromSeconds(_settings.DelayBetweenListingsSeconds), cancellationToken);
                }
            }
            catch (CollectorUnavailableException exception)
            {
                _logger.LogError("A coleta de {Seller} parou nesta rodada: {Reason}", group.First().Listing.SellerName, exception.Message);
            }
        }
    }

    /// <summary>Se já passou o intervalo desde a última tentativa, com ou sem sucesso.</summary>
    public static bool IsDue(ResponseListingJson listing, DateTime limit)
    {
        return (listing.LatestPrice is null || listing.LatestPrice.CollectedAt <= limit)
            && (listing.LastErrorAt is null || listing.LastErrorAt <= limit);
    }

    private async Task Collect(ResponseListingJson listing, Uri url, IPriceCollector collector, CancellationToken cancellationToken)
    {
        switch (await collector.Collect(url, cancellationToken))
        {
            case CollectionResult.Collected price:
                await _api.AddPrice(listing.Id, new RequestPriceJson
                {
                    CashPrice = price.CashPrice,
                    ShippingPrice = price.ShippingPrice,
                    SoldBy = price.SoldBy
                }, cancellationToken);

                _logger.LogInformation("{Url}: R$ {Price}, vendido por {SoldBy}", listing.Url, price.CashPrice, price.SoldBy);
                break;

            case CollectionResult.Failed failure:
                await _api.RegisterError(listing.Id, failure.Message, cancellationToken);

                _logger.LogWarning("{Url}: {Message}", listing.Url, failure.Message);
                break;

            case CollectionResult.Skipped skipped:
                _logger.LogInformation("{Url}: ignorado. {Reason}", listing.Url, skipped.Reason);
                break;
        }
    }

    private static Uri? ToUri(string url) => Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri : null;
}
