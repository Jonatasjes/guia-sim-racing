namespace GuiaSimRacing.Domain.Repositories.Listing;

public interface IListingWriteOnlyRepository
{
    Task Add(Entities.Listing listing);

    Task AddPrice(Entities.PriceSnapshot price);
}
