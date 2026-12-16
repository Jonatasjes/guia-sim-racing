namespace GuiaSimRacing.Domain.Repositories.Product;

public interface IProductReadOnlyRepository
{
    /// <summary>Uma página dos produtos em ordem alfabética, sem rastreamento, com o total de produtos.</summary>
    Task<(int TotalCount, List<Entities.Product> Items)> GetPaginated(int page, int pageSize);
}
