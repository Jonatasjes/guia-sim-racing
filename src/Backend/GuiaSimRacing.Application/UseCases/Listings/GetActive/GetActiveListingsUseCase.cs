using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Listing;

namespace GuiaSimRacing.Application.UseCases.Listings.GetActive;

/// <summary>Lista os anúncios ativos de lojas ativas, de todos os produtos, para a coleta automática.</summary>
public class GetActiveListingsUseCase : IGetActiveListingsUseCase
{
    private readonly IListingReadOnlyRepository _repository;

    public GetActiveListingsUseCase(IListingReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ResponseListingJson>> Execute()
    {
        return ProductPricing.ByProduct(await _repository.GetCurrent(), DateTime.UtcNow).Values
            .SelectMany(pricing => pricing.Listings)
            .Where(listing => listing.Status != ListingStatus.Inactive)
            .Select(listing => listing.ToResponse())
            .OrderBy(listing => listing.SellerName)
            .ThenBy(listing => listing.Id)
            .ToList();
    }
}
