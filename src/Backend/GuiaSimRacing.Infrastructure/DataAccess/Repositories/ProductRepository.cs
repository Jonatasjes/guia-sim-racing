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

    async Task<Product?> IProductReadOnlyRepository.GetById(Guid id)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .Include(product => product.Categories.OrderBy(category => category.Name))
            .FirstOrDefaultAsync(product => product.Id == id);
    }

    public async Task<(int TotalCount, List<Product> Items)> GetAll(int page, int pageSize)
    {
        var totalCount = await _dbContext.Products.CountAsync();

        var items = await _dbContext.Products
            .AsNoTracking()
            .Include(product => product.Categories.OrderBy(category => category.Name))
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (totalCount, items);
    }

    async Task<Product?> IProductUpdateOnlyRepository.GetById(Guid id)
    {
        return await _dbContext.Products
            .Include(product => product.Categories)
            .FirstOrDefaultAsync(product => product.Id == id);
    }
}
