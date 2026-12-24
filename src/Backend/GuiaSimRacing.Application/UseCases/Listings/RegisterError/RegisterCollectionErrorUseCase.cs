using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Listings.RegisterError;

/// <summary>Registra que a coleta do anúncio falhou. Ele fica desatualizado até receber um novo preço.</summary>
public class RegisterCollectionErrorUseCase : IRegisterCollectionErrorUseCase
{
    private const int MESSAGE_MAX_LENGTH = 500;

    private readonly IListingUpdateOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterCollectionErrorUseCase(IListingUpdateOnlyRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid listingId, RequestCollectionErrorJson request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            throw new ErrorOnValidationException([ResourceMessagesException.COLLECTION_ERROR_REQUIRED]);

        var listing = await _repository.GetById(listingId)
            ?? throw new NotFoundException(ResourceMessagesException.LISTING_NOT_FOUND);

        var message = request.Message.Trim();

        listing.LastError = message.Length > MESSAGE_MAX_LENGTH ? message[..MESSAGE_MAX_LENGTH] : message;
        listing.LastErrorAt = DateTime.UtcNow;

        await _unitOfWork.Commit();
    }
}
