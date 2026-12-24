namespace GuiaSimRacing.Application.UseCases.Listings.ConfirmPrice;

public interface IConfirmListingPriceUseCase
{
    Task Execute(Guid listingId);
}
