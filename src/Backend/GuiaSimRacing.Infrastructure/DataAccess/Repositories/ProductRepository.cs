using GuiaSimRacing.Domain.Dtos;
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

    public async Task<bool> DeleteById(Guid id)
    {
        var rows = await _dbContext
            .Products
            .Where(product => product.Id == id)
            .ExecuteDeleteAsync();

        return rows > 0;
    }

    async Task<Product?> IProductReadOnlyRepository.GetById(Guid id)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .Include(product => product.Categories.OrderBy(category => category.Name))
            .FirstOrDefaultAsync(product => product.Id == id);
    }

    public async Task<(int TotalCount, List<Product> Items)> Filter(int page, int pageSize, ProductFilterDto? filter)
    {
        var query = _dbContext.Products.AsNoTracking();

        if (filter is not null)
        {
            if (string.IsNullOrWhiteSpace(filter.Search) == false)
            {
                var pattern = $"%{EscapeLikePattern(filter.Search.Trim())}%";

                query = query.Where(product =>
                    EF.Functions.ILike(product.Name, pattern) ||
                    (product.Brand != null && EF.Functions.ILike(product.Brand, pattern)) ||
                    (product.Model != null && EF.Functions.ILike(product.Model, pattern)));
            }

            if (filter.Tiers is { Count: > 0 })
                query = query.Where(product => filter.Tiers.Contains(product.Tier));

            if (filter.CategoryIds is { Count: > 0 })
                query = query.Where(product => product.Categories.Any(category => filter.CategoryIds.Contains(category.Id)));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .Include(product => product.Categories.OrderBy(category => category.Name))
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (totalCount, items);
    }

    // Evita que % e _ digitados pelo usuário virem curingas no ILIKE.
    private static string EscapeLikePattern(string value) =>
        value.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");

    async Task<Product?> IProductUpdateOnlyRepository.GetById(Guid id)
    {
        return await _dbContext.Products
            .Include(product => product.Categories)
            .FirstOrDefaultAsync(product => product.Id == id);
    }
}
