using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Product;

namespace GuiaSimRacing.Application.UseCases.Prices.GetSummary;

/// <summary>Totais para os cartões da página de preços.</summary>
public class GetPriceSummaryUseCase : IGetPriceSummaryUseCase
{
    private readonly IListingReadOnlyRepository _listingRepository;
    private readonly IProductReadOnlyRepository _productRepository;

    public GetPriceSummaryUseCase(IListingReadOnlyRepository listingRepository, IProductReadOnlyRepository productRepository)
    {
        _listingRepository = listingRepository;
        _productRepository = productRepository;
    }

    public async Task<ResponsePriceSummaryJson> Execute()
    {
        var pricings = ProductPricing.ByProduct(await _listingRepository.GetCurrent(), DateTime.UtcNow).Values;
        var totalProducts = await _productRepository.Count();

        return new ResponsePriceSummaryJson
        {
            ProductsWithPrice = pricings.Count(pricing => pricing.Best is not null),
            ProductsWithoutListings = totalProducts - pricings.Count(pricing => pricing.SellerCount > 0),
            OutdatedListings = pricings.Sum(pricing => pricing.OutdatedCount),
            SuspiciousListings = pricings.Sum(pricing => pricing.SuspiciousCount),
            LastCollectedAt = pricings.Max(pricing => pricing.LastCollectedAt)
        };
    }
}
