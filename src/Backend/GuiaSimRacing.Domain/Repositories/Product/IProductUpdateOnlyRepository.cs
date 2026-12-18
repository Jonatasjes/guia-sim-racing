namespace GuiaSimRacing.Domain.Repositories.Product;

public interface IProductUpdateOnlyRepository
{
    /// <summary>Carrega todos os produtos, com os componentes de cada um, com rastreamento.</summary>
    Task<List<Entities.Product>> GetAll();

    /// <summary>O produto, sem os componentes, com rastreamento. Null se não existir.</summary>
    Task<Entities.Product?> GetById(Guid id);
}
