using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Prices.GetHistory;

/// <summary>Histórico de preços do produto para o gráfico, separado por anúncio.</summary>
public class GetPriceHistoryUseCase : IGetPriceHistoryUseCase
{
    private const int DEFAULT_DAYS = 90;
    private const int MAX_DAYS = 730;

    private readonly IListingReadOnlyRepository _listingRepository;
    private readonly IProductReadOnlyRepository _productRepository;

    public GetPriceHistoryUseCase(IListingReadOnlyRepository listingRepository, IProductReadOnlyRepository productRepository)
    {
        _listingRepository = listingRepository;
        _productRepository = productRepository;
    }

    public async Task<List<ResponsePriceHistoryJson>> Execute(Guid productId, int days, bool onlyVisible)
    {
        if (await _productRepository.ExistsById(productId, onlyVisible) == false)
            throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        if (days <= 0)
            days = DEFAULT_DAYS;

        if (days > MAX_DAYS)
            days = MAX_DAYS;

        var listings = await _listingRepository.GetCurrent(productId);
        var history = await _listingRepository.GetPriceHistory(productId, DateTime.UtcNow.AddDays(-days));

        if (onlyVisible)
        {
            var pricing = new ProductPricing(listings, DateTime.UtcNow);

            // Do anúncio com preço suspeito sai só esse preço; o histórico anterior continua valendo.
            var suspiciousPriceIds = pricing.Listings
                .Where(listing => listing.Status == ListingStatus.Suspicious)
                .Select(listing => listing.Current.LatestPrice!.Id)
                .ToHashSet();

            listings = pricing.Listings
                .Where(listing => listing.Status != ListingStatus.Inactive)
                .Select(listing => listing.Current)
                .ToList();
            history = history.Where(price => suspiciousPriceIds.Contains(price.Id) == false).ToList();
        }

        var prices = history.ToLookup(price => price.ListingId);

        // Anúncio sem preço no período não vira linha no gráfico.
        return listings
            .Where(current => prices.Contains(current.Listing.Id))
            .OrderBy(current => current.Seller.Name)
            .ThenBy(current => current.Listing.Id)
            .Select(current => new ResponsePriceHistoryJson
            {
                ListingId = current.Listing.Id,
                SellerName = current.Seller.Name,
                IsActive = current.Listing.IsActive && current.Seller.IsActive,
                Prices = prices[current.Listing.Id].Select(price => price.ToResponse()).ToList()
            })
            .ToList();
    }
}
