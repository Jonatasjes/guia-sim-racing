using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Listings.GetActive;

public interface IGetActiveListingsUseCase
{
    Task<List<ResponseListingJson>> Execute();
}
