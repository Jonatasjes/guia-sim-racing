using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Product;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class ProductRepository : IProductWriteOnlyRepository, IProductUpdateOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public ProductRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Product product) => await _dbContext.Products.AddAsync(product);

    public async Task<List<Product>> GetAll()
    {
        return await _dbContext.Products
            .Include(product => product.Components)
            .ToListAsync();
    }
}
