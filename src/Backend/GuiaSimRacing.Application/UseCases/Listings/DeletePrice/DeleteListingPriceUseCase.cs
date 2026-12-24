using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Listings.DeletePrice;

/// <summary>Apaga um preço lançado errado. O preço atual do anúncio passa a ser o mais recente que sobrar.</summary>
public class DeleteListingPriceUseCase : IDeleteListingPriceUseCase
{
    private readonly IListingWriteOnlyRepository _repository;

    public DeleteListingPriceUseCase(IListingWriteOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task Execute(Guid listingId, Guid priceId)
    {
        var deleted = await _repository.DeletePrice(listingId, priceId);

        if (deleted == false)
            throw new NotFoundException(ResourceMessagesException.PRICE_NOT_FOUND);
    }
}
