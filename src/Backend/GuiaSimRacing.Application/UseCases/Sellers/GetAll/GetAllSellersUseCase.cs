using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Seller;

namespace GuiaSimRacing.Application.UseCases.Sellers.GetAll;

/// <summary>Lista as lojas com a situação da coleta de cada uma.</summary>
public class GetAllSellersUseCase : IGetAllSellersUseCase
{
    private readonly ISellerReadOnlyRepository _sellerRepository;
    private readonly IListingReadOnlyRepository _listingRepository;

    public GetAllSellersUseCase(ISellerReadOnlyRepository sellerRepository, IListingReadOnlyRepository listingRepository)
    {
        _sellerRepository = sellerRepository;
        _listingRepository = listingRepository;
    }

    public async Task<List<ResponseSellerJson>> Execute()
    {
        var sellers = await _sellerRepository.GetAll();

        var listings = ProductPricing.ByProduct(await _listingRepository.GetCurrent(), DateTime.UtcNow).Values
            .SelectMany(pricing => pricing.Listings)
            .ToLookup(listing => listing.Current.Seller.Id);

        return sellers.Select(seller => seller.ToResponse(listings[seller.Id])).ToList();
    }
}
