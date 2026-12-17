namespace GuiaSimRacing.Domain.Repositories.Product;

public interface IProductReadOnlyRepository
{
    /// <summary>Uma página dos produtos em ordem alfabética, sem rastreamento, com o total de produtos.</summary>
    Task<(int TotalCount, List<Entities.Product> Items)> GetPaginated(int page, int pageSize);

    /// <summary>
    /// O produto com os componentes (já com os dados do tipo de cada um) e as peças combinadas
    /// de câmbios e freios de mão, sem rastreamento. Null se não existir.
    /// </summary>
    Task<Entities.Product?> GetById(Guid id);

    /// <summary>
    /// Para cada componente informado que também é vendido sozinho, o id do produto avulso
    /// (qualquer produto que não seja Kit). Componentes que só vêm em kits ficam de fora.
    /// </summary>
    Task<Dictionary<Guid, Guid>> GetStandaloneProductIdsByComponentIds(List<Guid> componentIds);
}
