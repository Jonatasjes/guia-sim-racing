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

    async Task<Product?> IProductUpdateOnlyRepository.GetById(Guid id)
    {
        return await _dbContext.Products
            .Include(product => product.Categories)
            .FirstOrDefaultAsync(product => product.Id == id);
    }
}
