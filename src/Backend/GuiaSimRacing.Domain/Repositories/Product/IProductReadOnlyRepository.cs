using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Repositories.Product;

public interface IProductReadOnlyRepository
{
    /// <summary>
    /// Uma página dos produtos em ordem alfabética, sem rastreamento, com o total de produtos
    /// que atendem ao filtro. Filtro null traz todos.
    /// </summary>
    Task<(int TotalCount, List<Entities.Product> Items)> GetPaginated(int page, int pageSize, ProductFilterDto? filter);

    /// <summary>
    /// O produto com os componentes (já com os dados do tipo de cada um) e as peças combinadas
    /// de câmbios e freios de mão, sem rastreamento. Null se não existir.
    /// </summary>
    Task<Entities.Product?> GetById(Guid id);

    /// <summary>O mesmo que <see cref="GetById"/>, pelo endereço do produto no site.</summary>
    Task<Entities.Product?> GetBySlug(string slug);

    /// <param name="onlyActive">true: um produto desativado conta como se não existisse.</param>
    Task<bool> ExistsById(Guid id, bool onlyActive = false);

    Task<int> Count();

    /// <summary>O tipo de cada produto informado. Ids que não existem ficam de fora.</summary>
    Task<Dictionary<Guid, ProductType>> GetTypesByIds(List<Guid> ids);

    /// <summary>Produtos, avulsos ou kits, que contêm algum dos componentes, com os componentes deles.</summary>
    Task<List<Entities.Product>> GetByComponentIds(List<Guid> componentIds, bool onlyActive = false);

    /// <summary>
    /// Para cada componente informado que também é vendido sozinho, o id e o slug do produto avulso
    /// (qualquer produto que não seja Kit). Componentes que só vêm em kits ficam de fora.
    /// </summary>
    /// <param name="onlyActive">true: ignora os produtos desativados, para o site não linkar uma página que não abre.</param>
    Task<Dictionary<Guid, ProductLinkDto>> GetStandaloneProductsByComponentIds(List<Guid> componentIds, bool onlyActive = false);

    /// <summary>
    /// Produtos que contêm o componente, em ordem alfabética, com os componentes carregados
    /// (para a imagem do produto), sem rastreamento.
    /// </summary>
    Task<List<Entities.Product>> GetByComponentId(Guid componentId);

    /// <summary>Dos produtos informados, os que estão ativados.</summary>
    Task<List<Guid>> GetActiveIds(List<Guid> ids);

    /// <summary>
    /// Produtos ativados com review, do review mais novo para o mais antigo, com os componentes carregados,
    /// sem rastreamento.
    /// </summary>
    Task<(int TotalCount, List<Entities.Product> Items)> GetReviewed(int page, int pageSize);

    /// <summary>Quantos produtos ativados há de cada tipo. Tipos sem nenhum ficam de fora.</summary>
    Task<Dictionary<ProductType, int>> CountActiveByType();

    /// <summary>Quantos produtos ativados há em cada nível. Níveis sem nenhum ficam de fora.</summary>
    Task<Dictionary<TargetLevel, int>> CountActiveByTargetLevel();

    /// <summary>Todos os produtos com os componentes carregados, por SKU, sem rastreamento.</summary>
    Task<List<Entities.Product>> GetAllWithComponents();
}
