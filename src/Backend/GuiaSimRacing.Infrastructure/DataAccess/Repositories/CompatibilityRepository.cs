using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Compatibility;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class CompatibilityRepository : ICompatibilityWriteOnlyRepository, ICompatibilityUpdateOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public CompatibilityRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Compatibility compatibility) => await _dbContext.Compatibilities.AddAsync(compatibility);

    public void Remove(Compatibility compatibility) => _dbContext.Compatibilities.Remove(compatibility);

    public async Task<List<Compatibility>> GetAll() => await _dbContext.Compatibilities.ToListAsync();
}
