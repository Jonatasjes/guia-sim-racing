using GuiaSimRacing.Domain.Dtos;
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

    public async Task<bool> DeleteById(Guid id)
    {
        var rows = await _dbContext.Products
            .Where(product => product.Id == id)
            .ExecuteDeleteAsync();

        return rows > 0;
    }

    public async Task<(int TotalCount, List<Product> Items)> GetPaginated(int page, int pageSize, ProductFilterDto? filter)
    {
        var query = _dbContext.Products.AsNoTracking();

        if (filter is not null)
            query = ApplyFilter(query, filter);

        var totalCount = await query.CountAsync();

        var firstIds = filter?.FirstIds ?? [];

        // Os componentes vêm junto porque, sem imagem própria, o produto usa as imagens deles.
        var items = await query
            .Include(product => product.Components)
                .ThenInclude(productComponent => productComponent.Component)
            .AsSplitQuery()
            .OrderByDescending(product => firstIds.Contains(product.Id))
            .ThenBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (totalCount, items);
    }

    private IQueryable<Product> ApplyFilter(IQueryable<Product> query, ProductFilterDto filter)
    {
        if (filter.Ids is not null)
            query = query.Where(product => filter.Ids.Contains(product.Id));

        if (filter.ExcludedIds is { Count: > 0 })
            query = query.Where(product => filter.ExcludedIds.Contains(product.Id) == false);

        if (string.IsNullOrWhiteSpace(filter.Search) == false)
        {
            var pattern = $"%{EscapeLikePattern(filter.Search.Trim())}%";

            query = query.Where(product =>
                EF.Functions.ILike(product.Name, pattern) ||
                EF.Functions.ILike(product.Brand, pattern) ||
                EF.Functions.ILike(product.Model, pattern) ||
                EF.Functions.ILike(product.Sku, pattern));
        }

        if (filter.ProductTypes is { Count: > 0 })
            query = query.Where(product => filter.ProductTypes.Contains(product.ProductType));

        if (filter.Brands is { Count: > 0 })
            query = query.Where(product => filter.Brands.Contains(product.Brand.ToLower()));

        if (filter.Platforms is { } platforms && platforms != Platform.None)
            query = query.Where(product => (product.Platforms & platforms) != Platform.None);

        if (filter.TargetLevels is { Count: > 0 })
            query = query.Where(product => product.TargetLevel != null && filter.TargetLevels.Contains(product.TargetLevel.Value));

        if (filter.Statuses is { Count: > 0 })
            query = query.Where(product => filter.Statuses.Contains(product.Status));

        if (filter.CompatibleWithProductId is { } otherProductId)
        {
            var otherComponentIds = _dbContext.ProductComponents
                .Where(productComponent => productComponent.ProductId == otherProductId)
                .Select(productComponent => productComponent.ComponentId);

            // A compatibilidade vale nos dois sentidos: tanto faz quem está como origem ou destino.
            query = query.Where(product =>
                product.Id != otherProductId &&
                product.Components.Any(productComponent =>
                    _dbContext.Compatibilities.Any(compatibility =>
                        (compatibility.SourceId == productComponent.ComponentId && otherComponentIds.Contains(compatibility.TargetId)) ||
                        (compatibility.TargetId == productComponent.ComponentId && otherComponentIds.Contains(compatibility.SourceId)))));
        }

        if (filter.MinPeakTorqueNm is not null || filter.MaxPeakTorqueNm is not null)
        {
            var min = filter.MinPeakTorqueNm;
            var max = filter.MaxPeakTorqueNm;

            // Mínimo e máximo dentro do mesmo Any: a mesma base precisa atender aos dois.
            query = query.Where(product => product.Components.Any(productComponent =>
                productComponent.Component is WheelBase &&
                (min == null || ((WheelBase)productComponent.Component).PeakTorqueNm >= min) &&
                (max == null || ((WheelBase)productComponent.Component).PeakTorqueNm <= max)));
        }

        if (filter.MinLoadCellCapacityKg is not null || filter.MaxLoadCellCapacityKg is not null)
        {
            var min = filter.MinLoadCellCapacityKg;
            var max = filter.MaxLoadCellCapacityKg;

            query = query.Where(product => product.Components.Any(productComponent =>
                productComponent.Component is Pedal &&
                ((Pedal)productComponent.Component).LoadCellCapacityKg != null &&
                (min == null || ((Pedal)productComponent.Component).LoadCellCapacityKg >= min) &&
                (max == null || ((Pedal)productComponent.Component).LoadCellCapacityKg <= max)));
        }

        if (filter.HasImages is { } hasImages)
        {
            // Mesma regra da imagem exibida: as próprias ou, sem elas, as dos componentes.
            query = hasImages
                ? query.Where(product =>
                    product.ImageUrls.Count > 0 ||
                    product.Components.Any(productComponent => productComponent.Component.ImageUrls.Count > 0))
                : query.Where(product =>
                    product.ImageUrls.Count == 0 &&
                    product.Components.All(productComponent => productComponent.Component.ImageUrls.Count == 0));
        }

        if (filter.HasReview is { } hasReview)
        {
            query = hasReview
                ? query.Where(product =>
                    (product.ReviewContent != null && product.ReviewContent != "") ||
                    (product.YoutubeUrl != null && product.YoutubeUrl != ""))
                : query.Where(product =>
                    (product.ReviewContent == null || product.ReviewContent == "") &&
                    (product.YoutubeUrl == null || product.YoutubeUrl == ""));
        }

        if (filter.IsActive is { } isActive)
            query = query.Where(product => product.IsActive == isActive);

        if (filter.HasTargetLevel is { } hasTargetLevel)
            query = query.Where(product => (product.TargetLevel != null) == hasTargetLevel);

        return query;
    }

    // Evita que % e _ digitados pelo usuário virem curingas no ILIKE.
    private static string EscapeLikePattern(string value) =>
        value.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");

    public async Task<bool> ExistsById(Guid id, bool onlyActive = false)
    {
        return await _dbContext.Products.AnyAsync(product => product.Id == id && (onlyActive == false || product.IsActive));
    }

    public async Task<int> Count() => await _dbContext.Products.CountAsync();

    public async Task<Dictionary<Guid, ProductType>> GetTypesByIds(List<Guid> ids)
    {
        return await _dbContext.Products
            .Where(product => ids.Contains(product.Id))
            .Select(product => new { product.Id, product.ProductType })
            .ToDictionaryAsync(product => product.Id, product => product.ProductType);
    }

    public async Task<Product?> GetById(Guid id) =>
        await WithComponentDetails().FirstOrDefaultAsync(product => product.Id == id);

    public async Task<Product?> GetBySlug(string slug) =>
        await WithComponentDetails().FirstOrDefaultAsync(product => product.Slug == slug);

    private IQueryable<Product> WithComponentDetails()
    {
        // Com TPT, carregar o Component já traz os dados da tabela do tipo (WheelBases, Pedals...).
        return _dbContext.Products
            .AsNoTracking()
            .Include(product => product.Components)
                .ThenInclude(productComponent => productComponent.Component)
                    .ThenInclude(component => ((Shifter)component).CombinedWith)
            .Include(product => product.Components)
                .ThenInclude(productComponent => productComponent.Component)
                    .ThenInclude(component => ((Handbrake)component).CombinedWith);
    }

    public async Task<Dictionary<Guid, ProductLinkDto>> GetStandaloneProductsByComponentIds(List<Guid> componentIds, bool onlyActive = false)
    {
        var links = await _dbContext.ProductComponents
            .AsNoTracking()
            .Where(productComponent =>
                componentIds.Contains(productComponent.ComponentId) &&
                productComponent.Product.ProductType != ProductType.Kit &&
                (onlyActive == false || productComponent.Product.IsActive))
            .OrderBy(productComponent => productComponent.Product.Name)
            .Select(productComponent => new
            {
                productComponent.ComponentId,
                Product = new ProductLinkDto(productComponent.ProductId, productComponent.Product.Slug)
            })
            .ToListAsync();

        // Se o mesmo componente for vendido avulso em mais de um produto, fica o primeiro pelo nome.
        return links
            .GroupBy(link => link.ComponentId)
            .ToDictionary(group => group.Key, group => group.First().Product);
    }

    public async Task<List<Product>> GetByComponentId(Guid componentId)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .Where(product => product.Components.Any(productComponent => productComponent.ComponentId == componentId))
            .Include(product => product.Components)
                .ThenInclude(productComponent => productComponent.Component)
            .AsSplitQuery()
            .OrderBy(product => product.Name)
            .ToListAsync();
    }

    public async Task<List<Product>> GetByComponentIds(List<Guid> componentIds, bool onlyActive = false)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .Where(product =>
                (onlyActive == false || product.IsActive) &&
                product.Components.Any(productComponent => componentIds.Contains(productComponent.ComponentId)))
            .Include(product => product.Components)
                .ThenInclude(productComponent => productComponent.Component)
            .AsSplitQuery()
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .ToListAsync();
    }

    public async Task<List<Guid>> GetActiveIds(List<Guid> ids)
    {
        return await _dbContext.Products
            .Where(product => product.IsActive && ids.Contains(product.Id))
            .Select(product => product.Id)
            .ToListAsync();
    }

    public async Task<(int TotalCount, List<Product> Items)> GetReviewed(int page, int pageSize)
    {
        var query = _dbContext.Products
            .AsNoTracking()
            .Where(product => product.IsActive && product.ReviewPublishedAt != null);

        var totalCount = await query.CountAsync();

        var items = await query
            .Include(product => product.Components)
                .ThenInclude(productComponent => productComponent.Component)
            .AsSplitQuery()
            .OrderByDescending(product => product.ReviewPublishedAt)
            .ThenBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (totalCount, items);
    }

    public async Task<Dictionary<ProductType, int>> CountActiveByType()
    {
        return await _dbContext.Products
            .Where(product => product.IsActive)
            .GroupBy(product => product.ProductType)
            .Select(group => new { group.Key, Count = group.Count() })
            .ToDictionaryAsync(group => group.Key, group => group.Count);
    }

    public async Task<Dictionary<TargetLevel, int>> CountActiveByTargetLevel()
    {
        return await _dbContext.Products
            .Where(product => product.IsActive && product.TargetLevel != null)
            .GroupBy(product => product.TargetLevel!.Value)
            .Select(group => new { group.Key, Count = group.Count() })
            .ToDictionaryAsync(group => group.Key, group => group.Count);
    }

    public async Task<List<Product>> GetAllWithComponents()
    {
        return await _dbContext.Products
            .AsNoTracking()
            .Include(product => product.Components)
                .ThenInclude(productComponent => productComponent.Component)
            .AsSplitQuery()
            .OrderBy(product => product.Sku)
            .ToListAsync();
    }

    async Task<Product?> IProductUpdateOnlyRepository.GetById(Guid id)
    {
        return await _dbContext.Products.FirstOrDefaultAsync(product => product.Id == id);
    }

    public async Task<List<Product>> GetAll()
    {
        return await _dbContext.Products
            .Include(product => product.Components)
            .ToListAsync();
    }
}
