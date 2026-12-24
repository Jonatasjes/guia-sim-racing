namespace GuiaSimRacing.Domain.Repositories.Seller;

public interface ISellerUpdateOnlyRepository
{
    /// <summary>A loja, com rastreamento. Null se não existir.</summary>
    Task<Entities.Seller?> GetById(Guid id);
}
