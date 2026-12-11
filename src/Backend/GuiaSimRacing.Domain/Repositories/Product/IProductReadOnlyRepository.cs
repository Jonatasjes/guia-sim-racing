using GuiaSimRacing.Domain.Dtos;

namespace GuiaSimRacing.Domain.Repositories.Product;

public interface IProductReadOnlyRepository
{
    Task<Entities.Product?> GetById(Guid id);
    Task<(int TotalCount, List<Entities.Product> Items)> Filter(int page, int pageSize, ProductFilterDto? filter);
}
