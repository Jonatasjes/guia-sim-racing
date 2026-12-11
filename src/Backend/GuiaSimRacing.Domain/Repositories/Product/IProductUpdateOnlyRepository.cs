namespace GuiaSimRacing.Domain.Repositories.Product;

public interface IProductUpdateOnlyRepository
{
    Task<Entities.Product?> GetById(Guid id);
}
