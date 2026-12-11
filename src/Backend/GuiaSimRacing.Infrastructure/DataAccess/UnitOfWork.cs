using GuiaSimRacing.Domain.Repositories;

namespace GuiaSimRacing.Infrastructure.DataAccess;

internal class UnitOfWork : IUnitOfWork
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public UnitOfWork(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Commit() => await _dbContext.SaveChangesAsync();
}
