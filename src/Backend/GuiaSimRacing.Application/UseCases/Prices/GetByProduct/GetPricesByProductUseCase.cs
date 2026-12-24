using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Prices.GetByProduct;

/// <summary>Preços do produto, com todos os anúncios.</summary>
public class GetPricesByProductUseCase : IGetPricesByProductUseCase
{
    private readonly IListingReadOnlyRepository _listingRepository;
    private readonly IProductReadOnlyRepository _productRepository;

    public GetPricesByProductUseCase(IListingReadOnlyRepository listingRepository, IProductReadOnlyRepository productRepository)
    {
        _listingRepository = listingRepository;
        _productRepository = productRepository;
    }

    public async Task<ResponseProductPricesJson> Execute(Guid productId)
    {
        var product = await _productRepository.GetById(productId)
            ?? throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        var pricing = new ProductPricing(await _listingRepository.GetCurrent(productId), DateTime.UtcNow);

        var response = product.ToPricingResponse<ResponseProductPricesJson>(pricing);
        response.Listings = pricing.Listings
            .OrderBy(listing => listing.Status)
            .ThenBy(listing => listing.Current.LatestPrice?.CashPrice)
            .ThenBy(listing => listing.Current.Seller.Name)
            .Select(listing => listing.ToResponse())
            .ToList();

        return response;
    }
}
