using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Enums;
using GuiaSimRacing.Domain.Repositories.Comparison;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class ComparisonRepository : IComparisonWriteOnlyRepository, IComparisonReadOnlyRepository, IComparisonUpdateOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public ComparisonRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Comparison comparison) => await _dbContext.Comparisons.AddAsync(comparison);

    public async Task<bool> DeleteById(Guid id)
    {
        var rows = await _dbContext.Comparisons
            .Where(comparison => comparison.Id == id)
            .ExecuteDeleteAsync();

        return rows > 0;
    }

    public async Task<(int TotalCount, List<Comparison> Items)> GetPaginated(int page, int pageSize, Guid? productId, bool onlyVisible)
    {
        var query = onlyVisible ? Visible() : _dbContext.Comparisons;

        if (productId is not null)
            query = query.Where(comparison => comparison.Products.Any(comparisonProduct => comparisonProduct.ProductId == productId));

        var totalCount = await query.CountAsync();

        var items = await WithProducts(query)
            .OrderByDescending(comparison => comparison.UpdatedAt)
            .ThenBy(comparison => comparison.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        if (onlyVisible)
            items.ForEach(comparison => comparison.RemoveInactiveProducts());

        return (totalCount, items);
    }

    public async Task<Comparison?> GetById(Guid id)
    {
        return await WithProducts(_dbContext.Comparisons)
            .SingleOrDefaultAsync(comparison => comparison.Id == id);
    }

    public async Task<Comparison?> GetVisibleBySlug(string slug)
    {
        var comparison = await WithProducts(Visible())
            .Include(comparison => comparison.Products)
                .ThenInclude(comparisonProduct => comparisonProduct.Product)
                    .ThenInclude(product => product.Components)
                        .ThenInclude(productComponent => productComponent.Component)
                            .ThenInclude(component => ((Shifter)component).CombinedWith)
            .Include(comparison => comparison.Products)
                .ThenInclude(comparisonProduct => comparisonProduct.Product)
                    .ThenInclude(product => product.Components)
                        .ThenInclude(productComponent => productComponent.Component)
                            .ThenInclude(component => ((Handbrake)component).CombinedWith)
            .SingleOrDefaultAsync(comparison => comparison.Slug == slug);

        comparison?.RemoveInactiveProducts();

        return comparison;
    }

    public async Task<List<Comparison>> GetVisibleByProductId(Guid productId)
    {
        var comparisons = await WithProducts(Visible())
            .Where(comparison => comparison.Products.Any(comparisonProduct => comparisonProduct.ProductId == productId))
            .OrderByDescending(comparison => comparison.UpdatedAt)
            .ThenBy(comparison => comparison.Id)
            .ToListAsync();

        comparisons.ForEach(comparison => comparison.RemoveInactiveProducts());

        return comparisons;
    }

    public async Task<bool> ExistsBySlug(string slug, Guid? ignoredId)
    {
        return await _dbContext.Comparisons.AnyAsync(comparison => comparison.Slug == slug && comparison.Id != ignoredId);
    }

    async Task<Comparison?> IComparisonUpdateOnlyRepository.GetById(Guid id)
    {
        return await _dbContext.Comparisons
            .Include(comparison => comparison.Products)
            .FirstOrDefaultAsync(comparison => comparison.Id == id);
    }

    /// <summary>
    /// O que o site pode mostrar: publicadas e com produtos válidos (mesma regra de
    /// <see cref="Comparison.HasValidProducts"/>, aqui em SQL).
    /// </summary>
    private IQueryable<Comparison> Visible()
    {
        return _dbContext.Comparisons.Where(comparison =>
            comparison.Status == ComparisonStatus.Published &&
            comparison.Products.Count(comparisonProduct => comparisonProduct.Product.IsActive) >= Comparison.MIN_PRODUCTS &&
            comparison.Products
                .Where(comparisonProduct => comparisonProduct.Product.IsActive)
                .Select(comparisonProduct => comparisonProduct.Product.ProductType)
                .Distinct()
                .Count() == 1);
    }

    // Os componentes vêm junto porque, sem imagem própria, o produto usa as imagens deles.
    private static IQueryable<Comparison> WithProducts(IQueryable<Comparison> query)
    {
        return query
            .AsNoTracking()
            .AsSplitQuery()
            .Include(comparison => comparison.Products)
                .ThenInclude(comparisonProduct => comparisonProduct.Product)
                    .ThenInclude(product => product.Components)
                        .ThenInclude(productComponent => productComponent.Component);
    }
}
