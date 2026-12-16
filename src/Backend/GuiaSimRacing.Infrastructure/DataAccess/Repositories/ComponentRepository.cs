using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Component;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class ComponentRepository : IComponentWriteOnlyRepository, IComponentUpdateOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public ComponentRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Component component) => await _dbContext.Components.AddAsync(component);

    public async Task<List<Component>> GetAll() => await _dbContext.Components.ToListAsync();
}
