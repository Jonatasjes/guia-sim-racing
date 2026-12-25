using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Prices.GetByProduct;

/// <summary>Preços do produto, com todos os anúncios ou, para o site, só os visíveis.</summary>
public class GetPricesByProductUseCase : IGetPricesByProductUseCase
{
    private readonly IListingReadOnlyRepository _listingRepository;
    private readonly IProductReadOnlyRepository _productRepository;

    public GetPricesByProductUseCase(IListingReadOnlyRepository listingRepository, IProductReadOnlyRepository productRepository)
    {
        _listingRepository = listingRepository;
        _productRepository = productRepository;
    }

    public async Task<ResponseProductPricesJson> Execute(Guid productId, bool onlyVisible)
    {
        var product = await _productRepository.GetById(productId)
            ?? throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        if (onlyVisible && product.IsActive == false)
            throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        var pricing = new ProductPricing(await _listingRepository.GetCurrent(productId), DateTime.UtcNow);

        var response = product.ToPricingResponse<ResponseProductPricesJson>(pricing);
        response.Listings = pricing.Listings
            .Where(listing => onlyVisible == false || listing.IsVisible)
            .OrderBy(listing => listing.Status)
            .ThenBy(listing => listing.Current.LatestPrice?.CashPrice)
            .ThenBy(listing => listing.Current.Seller.Name)
            .Select(listing => listing.ToResponse())
            .ToList();

        if (onlyVisible)
            HideAdminData(response);

        return response;
    }

    /// <summary>Deixa os totais de acordo com os anúncios que sobraram e tira o que é só do admin.</summary>
    private static void HideAdminData(ResponseProductPricesJson response)
    {
        response.SellerCount = response.Listings.Select(listing => listing.SellerId).Distinct().Count();
        response.LastCollectedAt = response.Listings.Max(listing => listing.LatestPrice?.CollectedAt);
        response.SuspiciousCount = 0;

        foreach (var listing in response.Listings)
        {
            listing.LastError = null;
            listing.LastErrorAt = null;
        }
    }
}
