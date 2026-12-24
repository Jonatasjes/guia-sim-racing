using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Listings.ConfirmPrice;

/// <summary>Marca o preço atual do anúncio como conferido, para ele deixar de ser suspeito.</summary>
public class ConfirmListingPriceUseCase : IConfirmListingPriceUseCase
{
    private readonly IListingUpdateOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ConfirmListingPriceUseCase(IListingUpdateOnlyRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid listingId)
    {
        if (await _repository.GetById(listingId) is null)
            throw new NotFoundException(ResourceMessagesException.LISTING_NOT_FOUND);

        var price = await _repository.GetLatestPrice(listingId)
            ?? throw new ErrorOnValidationException([ResourceMessagesException.LISTING_WITHOUT_PRICE]);

        price.IsConfirmed = true;

        await _unitOfWork.Commit();
    }
}
