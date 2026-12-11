namespace GuiaSimRacing.Domain.Repositories.Product;

public interface IProductReadOnlyRepository
{
    Task<Entities.Product?> GetById(Guid id);
}
