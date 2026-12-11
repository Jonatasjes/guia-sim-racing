using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Category;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class CategoryRepository : ICategoryWriteOnlyRepository, ICategoryReadOnlyRepository, ICategoryUpdateOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public CategoryRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Category category) => await _dbContext.Categories.AddAsync(category);

    public async Task<List<Category>> GetAll()
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync();
    }

    public async Task<bool> ExistsWithName(string name)
    {
        var normalizedName = name.ToLower();

        return await _dbContext.Categories.AnyAsync(category => category.Name.ToLower() == normalizedName);
    }

    public async Task<List<Category>> GetByIds(IEnumerable<Guid> ids)
    {
        return await _dbContext.Categories
            .Where(category => ids.Contains(category.Id))
            .ToListAsync();
    }
}
