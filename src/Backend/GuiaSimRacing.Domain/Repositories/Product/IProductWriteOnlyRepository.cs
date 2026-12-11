namespace GuiaSimRacing.Domain.Repositories.Product;

public interface IProductWriteOnlyRepository
{
    Task Add(Entities.Product product);
    Task<bool> DeleteById(Guid id);
}
