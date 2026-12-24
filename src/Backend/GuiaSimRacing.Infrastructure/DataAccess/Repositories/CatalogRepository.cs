using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Enums;
using GuiaSimRacing.Domain.Repositories.Catalog;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class CatalogRepository : ICatalogImportWriteOnlyRepository, ICatalogSummaryReadOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public CatalogRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(CatalogImport catalogImport) => await _dbContext.CatalogImports.AddAsync(catalogImport);

    public async Task<CatalogSummaryDto> GetSummary()
    {
        var products = _dbContext.Products.AsNoTracking();

        // Uma consulta por vez: o DbContext não aceita consultas em paralelo.
        var totalProducts = await products.CountAsync();
        var totalComponents = await _dbContext.Components.CountAsync();
        var totalCompatibilities = await _dbContext.Compatibilities.CountAsync();

        // Sem imagem própria o produto usa as dos componentes; só conta quem não tem nenhuma.
        var productsWithoutImages = await products.CountAsync(product =>
            product.ImageUrls.Count == 0 &&
            product.Components.All(productComponent => productComponent.Component.ImageUrls.Count == 0));

        var byType = await products
            .GroupBy(product => product.ProductType)
            .Select(group => new { ProductType = group.Key, Count = group.Count() })
            .ToListAsync();

        var byBrand = await products
            .GroupBy(product => product.Brand)
            .Select(group => new { Brand = group.Key, Count = group.Count() })
            .OrderByDescending(group => group.Count)
            .ThenBy(group => group.Brand)
            .ToListAsync();

        var lastImportAt = await _dbContext.CatalogImports
            .OrderByDescending(catalogImport => catalogImport.ImportedAt)
            .Select(catalogImport => (DateTime?)catalogImport.ImportedAt)
            .FirstOrDefaultAsync();

        // Todos os tipos aparecem, mesmo com zero, para o painel não mudar de forma.
        var productsByType = Enum.GetValues<ProductType>().ToDictionary(
            type => type,
            type => byType.FirstOrDefault(group => group.ProductType == type)?.Count ?? 0);

        return new CatalogSummaryDto
        {
            TotalProducts = totalProducts,
            TotalComponents = totalComponents,
            TotalCompatibilities = totalCompatibilities,
            ProductsWithoutImages = productsWithoutImages,
            ProductsByType = productsByType,
            ProductsByBrand = byBrand.Select(group => (group.Brand, group.Count)).ToList(),
            LastImportAt = lastImportAt,
        };
    }
}
