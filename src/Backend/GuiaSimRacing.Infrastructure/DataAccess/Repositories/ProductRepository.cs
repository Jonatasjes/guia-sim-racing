using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Enums;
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

    public async Task<Product?> GetById(Guid id)
    {
        // Com TPT, carregar o Component já traz os dados da tabela do tipo (WheelBases, Pedals...).
        return await _dbContext.Products
            .AsNoTracking()
            .Include(product => product.Components)
                .ThenInclude(productComponent => productComponent.Component)
                    .ThenInclude(component => ((Shifter)component).CombinedWith)
            .Include(product => product.Components)
                .ThenInclude(productComponent => productComponent.Component)
                    .ThenInclude(component => ((Handbrake)component).CombinedWith)
            .FirstOrDefaultAsync(product => product.Id == id);
    }

    public async Task<Dictionary<Guid, Guid>> GetStandaloneProductIdsByComponentIds(List<Guid> componentIds)
    {
        var links = await _dbContext.ProductComponents
            .AsNoTracking()
            .Where(productComponent =>
                componentIds.Contains(productComponent.ComponentId) &&
                productComponent.Product.ProductType != ProductType.Kit)
            .OrderBy(productComponent => productComponent.Product.Name)
            .Select(productComponent => new { productComponent.ComponentId, productComponent.ProductId })
            .ToListAsync();

        // Se o mesmo componente for vendido avulso em mais de um produto, fica o primeiro pelo nome.
        return links
            .GroupBy(link => link.ComponentId)
            .ToDictionary(group => group.Key, group => group.First().ProductId);
    }

    public async Task<List<Product>> GetAll()
    {
        return await _dbContext.Products
            .Include(product => product.Components)
            .ToListAsync();
    }
}
