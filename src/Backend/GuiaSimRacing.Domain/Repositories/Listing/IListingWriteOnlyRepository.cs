namespace GuiaSimRacing.Domain.Repositories.Listing;

public interface IListingWriteOnlyRepository
{
    Task Add(Entities.Listing listing);

    Task AddPrice(Entities.PriceSnapshot price);

    /// <summary>Apaga o preço direto no banco. Retorna false se ele não existir nesse anúncio.</summary>
    Task<bool> DeletePrice(Guid listingId, Guid priceId);
}
