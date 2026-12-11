namespace GuiaSimRacing.Domain.Repositories.Product;

public interface IProductReadOnlyRepository
{
    Task<Entities.Product?> GetById(Guid id);
    Task<(int TotalCount, List<Entities.Product> Items)> GetAll(int page, int pageSize);
}
