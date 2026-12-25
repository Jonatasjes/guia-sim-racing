using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Domain.Dtos;

namespace GuiaSimRacing.Application.UseCases.Prices;

/// <summary>Anúncio com a situação já calculada.</summary>
public record PricedListing(CurrentListingDto Current, ListingStatus Status)
{
    /// <summary>
    /// Se o site pode mostrar o anúncio. Preço suspeito espera a conferência no admin, porque pode estar
    /// errado; desatualizado e sem estoque aparecem, com a situação indicada.
    /// </summary>
    public bool IsVisible => Status is not (ListingStatus.Inactive or ListingStatus.NoPrice or ListingStatus.Suspicious);
}

/// <summary>
/// Regras de preço de um produto: a situação de cada anúncio, o melhor preço e a média. Nada disso é
/// guardado no banco; é calculado a cada consulta, com o preço mais recente de cada anúncio.
/// </summary>
public class ProductPricing
{
    /// <summary>Sem coleta há mais dias que isso, o anúncio fica desatualizado.</summary>
    public const int OUTDATED_AFTER_DAYS = 7;

    /// <summary>Preço abaixo dessa parte do preço de referência é suspeito (0,6 = 40% abaixo).</summary>
    public const decimal SUSPICIOUS_BELOW_RATIO = 0.6m;

    public List<PricedListing> Listings { get; }

    /// <summary>O anúncio com o menor preço à vista. No empate, o de menor frete conhecido.</summary>
    public PricedListing? Best { get; }

    /// <summary>Média entre as lojas, com o menor preço de cada uma.</summary>
    public decimal? Average { get; }

    public int SellerCount { get; }
    public DateTime? LastCollectedAt { get; }
    public int OutdatedCount => Listings.Count(listing => listing.Status == ListingStatus.Outdated);
    public int SuspiciousCount => Listings.Count(listing => listing.Status == ListingStatus.Suspicious);

    /// <param name="listings">Todos os anúncios do produto.</param>
    /// <param name="now">Data atual, em UTC.</param>
    public ProductPricing(IEnumerable<CurrentListingDto> listings, DateTime now)
    {
        var priced = listings.Select(listing => new PricedListing(listing, GetStatus(listing, now))).ToList();
        var reference = GetReferencePrice(priced);

        Listings = priced
            .Select(listing => IsSuspicious(listing, reference) ? listing with { Status = ListingStatus.Suspicious } : listing)
            .ToList();

        var eligible = Listings.Where(IsEligible).ToList();

        Best = eligible
            .OrderBy(CashPrice)
            .ThenBy(listing => listing.Current.LatestPrice!.ShippingPrice ?? decimal.MaxValue)
            .FirstOrDefault();

        if (eligible.Count > 0)
        {
            Average = Math.Round(
                eligible.GroupBy(listing => listing.Current.Seller.Id).Average(seller => seller.Min(CashPrice)),
                2, MidpointRounding.AwayFromZero);
        }

        var active = Listings.Where(listing => listing.Status != ListingStatus.Inactive).ToList();

        SellerCount = active.Select(listing => listing.Current.Seller.Id).Distinct().Count();
        LastCollectedAt = active.Max(listing => listing.Current.LatestPrice?.CollectedAt);
    }

    /// <summary>Se o melhor preço está na faixa. Sem preço atual, nunca está.</summary>
    public bool IsBestPriceBetween(decimal? min, decimal? max) =>
        Best is not null && (min is null || CashPrice(Best) >= min) && (max is null || CashPrice(Best) <= max);

    /// <summary>Calcula os preços de vários produtos de uma vez, pelo id de cada um.</summary>
    public static Dictionary<Guid, ProductPricing> ByProduct(IEnumerable<CurrentListingDto> listings, DateTime now)
    {
        return listings
            .GroupBy(listing => listing.Listing.ProductId)
            .ToDictionary(product => product.Key, product => new ProductPricing(product, now));
    }

    /// <summary>A situação do anúncio sozinho. A suspeita depende dos outros anúncios e é vista depois.</summary>
    private static ListingStatus GetStatus(CurrentListingDto current, DateTime now)
    {
        if (current.Listing.IsActive == false || current.Seller.IsActive == false)
            return ListingStatus.Inactive;

        if (current.LatestPrice is null)
            return ListingStatus.NoPrice;

        if (current.HasCollectionError() || current.LatestPrice.CollectedAt < now.AddDays(-OUTDATED_AFTER_DAYS))
            return ListingStatus.Outdated;

        return current.LatestPrice.InStock ? ListingStatus.Current : ListingStatus.OutOfStock;
    }

    /// <summary>
    /// O preço do meio entre os anúncios válidos (com quantidade par, o maior dos dois do meio). Não é
    /// a média porque um único preço errado, muito alto ou muito baixo, já a desloca.
    /// </summary>
    private static decimal? GetReferencePrice(List<PricedListing> listings)
    {
        var prices = listings.Where(IsEligible).Select(CashPrice).Order().ToList();

        return prices.Count == 0 ? null : prices[prices.Count / 2];
    }

    private static bool IsSuspicious(PricedListing listing, decimal? reference) =>
        IsEligible(listing) &&
        listing.Current.LatestPrice!.IsConfirmed == false &&
        CashPrice(listing) <= reference * SUSPICIOUS_BELOW_RATIO;

    /// <summary>Se o anúncio entra no melhor preço e na média.</summary>
    private static bool IsEligible(PricedListing listing) => listing.Status == ListingStatus.Current;

    private static decimal CashPrice(PricedListing listing) => listing.Current.LatestPrice!.CashPrice;
}
