using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Listings.Create;

public interface ICreateListingUseCase
{
    Task<ResponseListingJson> Execute(Guid productId, RequestListingJson request);
}
