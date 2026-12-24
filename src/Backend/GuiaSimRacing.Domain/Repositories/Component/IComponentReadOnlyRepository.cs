using GuiaSimRacing.Domain.Dtos;

namespace GuiaSimRacing.Domain.Repositories.Component;

public interface IComponentReadOnlyRepository
{
    /// <summary>
    /// Uma página dos componentes, por tipo, marca e modelo, sem rastreamento, com o total que
    /// atende ao filtro. Filtro null traz todos.
    /// </summary>
    Task<(int TotalCount, List<ComponentSummaryDto> Items)> GetPaginated(int page, int pageSize, ComponentFilterDto? filter);

    /// <summary>
    /// O componente (já com os dados do tipo) e a peça combinada de câmbios e freios de mão,
    /// sem rastreamento. Null se não existir.
    /// </summary>
    Task<Entities.Component?> GetById(Guid id);

    /// <summary>
    /// Todos os componentes (com os dados do tipo e a peça combinada de câmbios e freios de mão),
    /// por SKU, sem rastreamento.
    /// </summary>
    Task<List<Entities.Component>> GetAllWithDetails();
}
