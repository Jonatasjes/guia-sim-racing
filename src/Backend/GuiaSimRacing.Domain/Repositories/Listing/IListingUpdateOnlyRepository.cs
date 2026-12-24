namespace GuiaSimRacing.Domain.Repositories.Listing;

public interface IListingUpdateOnlyRepository
{
    /// <summary>O anúncio, sem os preços, com rastreamento. Null se não existir.</summary>
    Task<Entities.Listing?> GetById(Guid id);

    /// <summary>O preço mais recente do anúncio, com rastreamento. Null se não houver nenhum.</summary>
    Task<Entities.PriceSnapshot?> GetLatestPrice(Guid listingId);
}
