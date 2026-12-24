using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Component;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class ComponentRepository : IComponentWriteOnlyRepository, IComponentUpdateOnlyRepository, IComponentReadOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public ComponentRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Component component) => await _dbContext.Components.AddAsync(component);

    public async Task<List<Component>> GetAll() => await _dbContext.Components.ToListAsync();

    public async Task<Component?> GetById(Guid id) => await _dbContext.Components.FirstOrDefaultAsync(component => component.Id == id);

    public async Task<(int TotalCount, List<ComponentSummaryDto> Items)> GetPaginated(int page, int pageSize, ComponentFilterDto? filter)
    {
        var query = _dbContext.Components.AsNoTracking();

        if (filter?.Search is { } search && string.IsNullOrWhiteSpace(search) == false)
        {
            var pattern = $"%{EscapeLikePattern(search.Trim())}%";

            query = query.Where(component =>
                EF.Functions.ILike(component.Sku, pattern) ||
                EF.Functions.ILike(component.Brand, pattern) ||
                EF.Functions.ILike(component.Model, pattern) ||
                (component.Series != null && EF.Functions.ILike(component.Series, pattern)));
        }

        if (filter?.ComponentType is { } componentType)
            query = query.Where(component => component.ComponentType == componentType);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(component => component.ComponentType)
            .ThenBy(component => component.Brand)
            .ThenBy(component => component.Model)
            .ThenBy(component => component.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(component => new ComponentSummaryDto(
                component,
                _dbContext.ProductComponents.Count(productComponent => productComponent.ComponentId == component.Id),
                _dbContext.Compatibilities.Count(compatibility => compatibility.SourceId == component.Id || compatibility.TargetId == component.Id)))
            .ToListAsync();

        return (totalCount, items);
    }

    async Task<Component?> IComponentReadOnlyRepository.GetById(Guid id)
    {
        // Com TPT, carregar o Component já traz os dados da tabela do tipo (WheelBases, Pedals...).
        return await _dbContext.Components
            .AsNoTracking()
            .Include(component => ((Shifter)component).CombinedWith)
            .Include(component => ((Handbrake)component).CombinedWith)
            .FirstOrDefaultAsync(component => component.Id == id);
    }

    // Evita que % e _ digitados pelo usuário virem curingas no ILIKE.
    private static string EscapeLikePattern(string value) =>
        value.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
}
