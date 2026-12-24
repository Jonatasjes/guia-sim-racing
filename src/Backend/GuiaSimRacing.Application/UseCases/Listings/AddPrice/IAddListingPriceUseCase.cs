using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Listings.AddPrice;

public interface IAddListingPriceUseCase
{
    Task<ResponsePriceJson> Execute(Guid listingId, RequestPriceJson request);
}
