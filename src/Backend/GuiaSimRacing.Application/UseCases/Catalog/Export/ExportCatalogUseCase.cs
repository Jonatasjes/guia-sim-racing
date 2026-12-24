using GuiaSimRacing.Domain.Repositories.Compatibility;
using GuiaSimRacing.Domain.Repositories.Component;
using GuiaSimRacing.Domain.Repositories.Product;

namespace GuiaSimRacing.Application.UseCases.Catalog.Export;

/// <summary>
/// Exporta o catálogo inteiro no formato da importação, para editar e importar de volta.
/// </summary>
public class ExportCatalogUseCase : IExportCatalogUseCase
{
    private readonly IComponentReadOnlyRepository _componentRepository;
    private readonly IProductReadOnlyRepository _productRepository;
    private readonly ICompatibilityReadOnlyRepository _compatibilityRepository;

    public ExportCatalogUseCase(
        IComponentReadOnlyRepository componentRepository,
        IProductReadOnlyRepository productRepository,
        ICompatibilityReadOnlyRepository compatibilityRepository)
    {
        _componentRepository = componentRepository;
        _productRepository = productRepository;
        _compatibilityRepository = compatibilityRepository;
    }

    public async Task<byte[]> Execute()
    {
        // Uma consulta por vez: o DbContext não aceita consultas em paralelo.
        var components = await _componentRepository.GetAllWithDetails();
        var products = await _productRepository.GetAllWithComponents();
        var compatibilities = await _compatibilityRepository.GetAll();

        return CatalogSpreadsheetWriter.Write(components, products, compatibilities);
    }
}
