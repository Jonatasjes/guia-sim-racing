using GuiaSimRacing.Communication.Requests;

namespace GuiaSimRacing.Application.UseCases.Listings.Update;

public interface IUpdateListingUseCase
{
    Task Execute(Guid id, RequestListingJson request);
}
