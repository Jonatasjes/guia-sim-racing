using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Product;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class ProductRepository : IProductWriteOnlyRepository, IProductReadOnlyRepository, IProductUpdateOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public ProductRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Product product) => await _dbContext.Products.AddAsync(product);

    public async Task<(int TotalCount, List<Product> Items)> GetPaginated(int page, int pageSize)
    {
        var query = _dbContext.Products.AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (totalCount, items);
    }

    public async Task<List<Product>> GetAll()
    {
        return await _dbContext.Products
            .Include(product => product.Components)
            .ToListAsync();
    }
}
