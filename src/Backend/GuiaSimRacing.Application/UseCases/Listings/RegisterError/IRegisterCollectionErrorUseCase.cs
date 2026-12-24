using GuiaSimRacing.Communication.Requests;

namespace GuiaSimRacing.Application.UseCases.Listings.RegisterError;

public interface IRegisterCollectionErrorUseCase
{
    Task Execute(Guid listingId, RequestCollectionErrorJson request);
}
