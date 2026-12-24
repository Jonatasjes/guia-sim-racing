using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Compatibility;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class CompatibilityRepository : ICompatibilityWriteOnlyRepository, ICompatibilityReadOnlyRepository, ICompatibilityUpdateOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public CompatibilityRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Compatibility compatibility) => await _dbContext.Compatibilities.AddAsync(compatibility);

    public void Remove(Compatibility compatibility) => _dbContext.Compatibilities.Remove(compatibility);

    public async Task<List<Compatibility>> GetAll() => await _dbContext.Compatibilities.ToListAsync();

    public async Task<List<Compatibility>> GetByComponentIds(List<Guid> componentIds)
    {
        return await _dbContext.Compatibilities
            .AsNoTracking()
            .Include(compatibility => compatibility.Source)
            .Include(compatibility => compatibility.Target)
            .Include(compatibility => compatibility.Required)
            .Where(compatibility =>
                componentIds.Contains(compatibility.SourceId) ||
                componentIds.Contains(compatibility.TargetId))
            .ToListAsync();
    }

    async Task<List<Compatibility>> ICompatibilityReadOnlyRepository.GetAll()
    {
        return await _dbContext.Compatibilities
            .AsNoTracking()
            .Include(compatibility => compatibility.Source)
            .Include(compatibility => compatibility.Target)
            .Include(compatibility => compatibility.Required)
            .ToListAsync();
    }
}
