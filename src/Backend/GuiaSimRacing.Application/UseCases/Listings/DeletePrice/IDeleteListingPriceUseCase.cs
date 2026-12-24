namespace GuiaSimRacing.Application.UseCases.Listings.DeletePrice;

public interface IDeleteListingPriceUseCase
{
    Task Execute(Guid listingId, Guid priceId);
}
