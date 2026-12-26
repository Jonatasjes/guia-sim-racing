using GuiaSimRacing.Application.UseCases.Catalog.Import.Spreadsheet;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Links;
using GuiaSimRacing.Domain.Repositories.Catalog;
using GuiaSimRacing.Domain.Repositories.Compatibility;
using GuiaSimRacing.Domain.Repositories.Component;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;
using IUnitOfWork = GuiaSimRacing.Domain.Repositories.IUnitOfWork;

namespace GuiaSimRacing.Application.UseCases.Catalog.Import;

/// <summary>
/// Importa a planilha do catálogo usando o SKU como chave:
/// componentes e produtos são criados ou atualizados; a composição de cada produto e as
/// compatibilidades passam a ser exatamente as da planilha. Se houver qualquer erro, nada é salvo.
/// </summary>
public class ImportCatalogUseCase : IImportCatalogUseCase
{
    private readonly IComponentUpdateOnlyRepository _componentReadRepository;
    private readonly IComponentWriteOnlyRepository _componentWriteRepository;
    private readonly IProductUpdateOnlyRepository _productReadRepository;
    private readonly IProductWriteOnlyRepository _productWriteRepository;
    private readonly ICompatibilityUpdateOnlyRepository _compatibilityReadRepository;
    private readonly ICompatibilityWriteOnlyRepository _compatibilityWriteRepository;
    private readonly ICatalogImportWriteOnlyRepository _catalogImportRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ImportCatalogUseCase(
        IComponentUpdateOnlyRepository componentReadRepository,
        IComponentWriteOnlyRepository componentWriteRepository,
        IProductUpdateOnlyRepository productReadRepository,
        IProductWriteOnlyRepository productWriteRepository,
        ICompatibilityUpdateOnlyRepository compatibilityReadRepository,
        ICompatibilityWriteOnlyRepository compatibilityWriteRepository,
        ICatalogImportWriteOnlyRepository catalogImportRepository,
        IUnitOfWork unitOfWork)
    {
        _componentReadRepository = componentReadRepository;
        _componentWriteRepository = componentWriteRepository;
        _productReadRepository = productReadRepository;
        _productWriteRepository = productWriteRepository;
        _compatibilityReadRepository = compatibilityReadRepository;
        _compatibilityWriteRepository = compatibilityWriteRepository;
        _catalogImportRepository = catalogImportRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseImportCatalogJson> Execute(Stream? file)
    {
        if (file is null || file.Length == 0)
            throw new ErrorOnValidationException([ResourceMessagesException.CATALOG_FILE_REQUIRED]);

        var catalog = CatalogSpreadsheetReader.Read(file);
        var errors = catalog.Errors;

        ThrowIfAny(errors);

        var response = new ResponseImportCatalogJson();

        var components = await ImportComponents(catalog, errors, response.Components);
        await ImportProducts(catalog, components, errors, response);
        await ImportCompatibilities(catalog, components, errors, response.Compatibilities);

        ThrowIfAny(errors);

        // Salvo na mesma transação: só fica registrada a importação que deu certo.
        await _catalogImportRepository.Add(new CatalogImport { ImportedAt = DateTime.UtcNow });

        await _unitOfWork.Commit();

        return response;
    }

    private async Task<Dictionary<string, Component>> ImportComponents(
        CatalogSpreadsheet catalog, List<string> errors, ResponseImportSummaryJson summary)
    {
        var existing = (await _componentReadRepository.GetAll())
            .ToDictionary(component => component.Sku, StringComparer.OrdinalIgnoreCase);

        var imported = new Dictionary<string, Component>(StringComparer.OrdinalIgnoreCase);

        foreach (var draft in catalog.Components)
        {
            var sku = draft.Entity.Sku;

            if (imported.ContainsKey(sku))
            {
                errors.Add(string.Format(ResourceMessagesException.CATALOG_SKU_DUPLICATED, draft.SheetName, draft.Row, sku));
                continue;
            }

            if (existing.TryGetValue(sku, out var component))
            {
                if (component.ComponentType != draft.Entity.ComponentType)
                {
                    errors.Add(string.Format(ResourceMessagesException.CATALOG_COMPONENT_TYPE_CHANGED, draft.SheetName, draft.Row, sku));
                    continue;
                }

                component.CopyFrom(draft.Entity);

                if (draft.HasImageColumn)
                    component.ImageUrls = draft.Entity.ImageUrls;

                summary.Updated++;
            }
            else
            {
                component = draft.Entity;
                await _componentWriteRepository.Add(component);
                summary.Created++;
            }

            imported[sku] = component;
        }

        // Componentes que estão no banco mas não na planilha continuam valendo para as ligações.
        foreach (var (sku, component) in existing)
            imported.TryAdd(sku, component);

        foreach (var draft in catalog.Components)
        {
            Guid? combinedWithId = null;

            if (draft.CombinedWithSku is not null)
            {
                if (imported.TryGetValue(draft.CombinedWithSku, out var combinedWith))
                    combinedWithId = combinedWith.Id;
                else
                    errors.Add(string.Format(ResourceMessagesException.CATALOG_COMPONENT_NOT_FOUND, draft.SheetName, draft.Row, draft.CombinedWithSku, "CombinedWithSKU"));
            }

            if (imported.TryGetValue(draft.Entity.Sku, out var component))
                component.SetCombinedWith(combinedWithId);
        }

        return imported;
    }

    private async Task ImportProducts(
        CatalogSpreadsheet catalog, Dictionary<string, Component> components, List<string> errors, ResponseImportCatalogJson response)
    {
        var existing = (await _productReadRepository.GetAll())
            .ToDictionary(product => product.Sku, StringComparer.OrdinalIgnoreCase);

        var imported = new Dictionary<string, (Product Product, int Row)>(StringComparer.OrdinalIgnoreCase);
        var slugs = existing.Values.Select(product => product.Slug).ToHashSet();

        foreach (var draft in catalog.Products)
        {
            var sku = draft.Entity.Sku;

            if (imported.ContainsKey(sku))
            {
                errors.Add(string.Format(ResourceMessagesException.CATALOG_SKU_DUPLICATED, "Products", draft.Row, sku));
                continue;
            }

            if (existing.TryGetValue(sku, out var product))
            {
                CopyProduct(product, draft);
                response.Products.Updated++;
            }
            else
            {
                product = draft.Entity;
                product.Slug = ProductSlug.Create(product.Name, product.Sku, slugs);
                await _productWriteRepository.Add(product);
                response.Products.Created++;
            }

            imported[sku] = (product, draft.Row);
        }

        var componentsByProduct = new Dictionary<string, Dictionary<Guid, short>>(StringComparer.OrdinalIgnoreCase);

        foreach (var draft in catalog.ProductComponents)
        {
            var hasProduct = imported.ContainsKey(draft.ProductSku);
            var hasComponent = components.TryGetValue(draft.ComponentSku, out var component);

            if (hasProduct == false)
                errors.Add(string.Format(ResourceMessagesException.CATALOG_PRODUCT_NOT_FOUND, "ProductComponents", draft.Row, draft.ProductSku));

            if (hasComponent == false)
                errors.Add(string.Format(ResourceMessagesException.CATALOG_COMPONENT_NOT_FOUND, "ProductComponents", draft.Row, draft.ComponentSku, "ComponentSKU"));

            if (hasProduct == false || hasComponent == false)
                continue;

            if (componentsByProduct.TryGetValue(draft.ProductSku, out var productComponents) == false)
                componentsByProduct[draft.ProductSku] = productComponents = new Dictionary<Guid, short>();

            if (productComponents.TryAdd(component!.Id, draft.Quantity) == false)
                errors.Add(string.Format(ResourceMessagesException.CATALOG_ROW_DUPLICATED, "ProductComponents", draft.Row));
        }

        foreach (var (sku, (product, row)) in imported)
        {
            if (componentsByProduct.TryGetValue(sku, out var wanted) == false)
            {
                errors.Add(string.Format(ResourceMessagesException.CATALOG_PRODUCT_WITHOUT_COMPONENTS, row, sku));
                continue;
            }

            SyncProductComponents(product, wanted, components, response.ProductComponents);
        }
    }

    private static void CopyProduct(Product target, ProductDraft draft)
    {
        var source = draft.Entity;

        target.Name = source.Name;
        target.Brand = source.Brand;
        target.Model = source.Model;
        target.Series = source.Series;
        target.Status = source.Status;
        target.ProductType = source.ProductType;
        target.Platforms = source.Platforms;
        target.Url = source.Url;
        target.WeightKg = source.WeightKg;
        target.Connection = source.Connection;
        target.TargetLevel = source.TargetLevel;
        target.LevelNotes = source.LevelNotes;
        target.Notes = source.Notes;

        if (draft.HasImageColumn)
            target.ImageUrls = source.ImageUrls;
    }

    /// <summary>Deixa a composição do produto igual à da planilha, mexendo só no que mudou.</summary>
    private static void SyncProductComponents(
        Product product, Dictionary<Guid, short> wanted, Dictionary<string, Component> components, ResponseImportSummaryJson summary)
    {
        foreach (var current in product.Components.ToList())
        {
            if (wanted.TryGetValue(current.ComponentId, out var quantity) == false)
            {
                product.Components.Remove(current);
                summary.Removed++;
            }
            else if (current.Quantity != quantity)
            {
                current.Quantity = quantity;
                summary.Updated++;
            }
        }

        var componentsById = components.Values.DistinctBy(component => component.Id).ToDictionary(component => component.Id);

        foreach (var (componentId, quantity) in wanted)
        {
            if (product.Components.Any(current => current.ComponentId == componentId))
                continue;

            product.Components.Add(new ProductComponent
            {
                ProductId = product.Id,
                Product = product,
                ComponentId = componentId,
                Component = componentsById[componentId],
                Quantity = quantity
            });

            summary.Created++;
        }
    }

    private async Task ImportCompatibilities(
        CatalogSpreadsheet catalog, Dictionary<string, Component> components, List<string> errors, ResponseImportSummaryJson summary)
    {
        // A mesma peça pode encaixar no mesmo destino de mais de um jeito: direto e por um adaptador
        // (RequiredSKU), ou por adaptadores diferentes. Por isso o item exigido também faz parte da chave.
        var existing = (await _compatibilityReadRepository.GetAll())
            .ToDictionary(compatibility => (compatibility.SourceId, compatibility.TargetId, compatibility.CompatibilityType, compatibility.RequiredId));

        var imported = new HashSet<(Guid, Guid, Domain.Enums.CompatibilityType, Guid?)>();

        foreach (var draft in catalog.Compatibilities)
        {
            var source = FindComponent(components, draft.SourceSku, "SourceSKU", draft.Row, errors);
            var target = FindComponent(components, draft.TargetSku, "TargetSKU", draft.Row, errors);
            var required = draft.RequiredSku is null ? null : FindComponent(components, draft.RequiredSku, "RequiredSKU", draft.Row, errors);

            if (source is null || target is null || (draft.RequiredSku is not null && required is null))
                continue;

            var key = (source.Id, target.Id, draft.Entity.CompatibilityType, required?.Id);

            if (imported.Add(key) == false)
            {
                errors.Add(string.Format(ResourceMessagesException.CATALOG_ROW_DUPLICATED, "Compatibility", draft.Row));
                continue;
            }

            if (existing.TryGetValue(key, out var compatibility))
            {
                compatibility.ConnectionMode = draft.Entity.ConnectionMode;
                compatibility.Platforms = draft.Entity.Platforms;
                compatibility.Notes = draft.Entity.Notes;
                compatibility.SourceReference = draft.Entity.SourceReference;
                summary.Updated++;
            }
            else
            {
                compatibility = draft.Entity;
                compatibility.SourceId = source.Id;
                compatibility.TargetId = target.Id;
                compatibility.RequiredId = required?.Id;
                await _compatibilityWriteRepository.Add(compatibility);
                summary.Created++;
            }
        }

        // A planilha é a fonte da verdade: compatibilidades que saíram dela são removidas.
        foreach (var (key, compatibility) in existing)
        {
            if (imported.Contains(key))
                continue;

            _compatibilityWriteRepository.Remove(compatibility);
            summary.Removed++;
        }
    }

    private static Component? FindComponent(Dictionary<string, Component> components, string sku, string column, int row, List<string> errors)
    {
        if (components.TryGetValue(sku, out var component))
            return component;

        if (sku.Length > 0)
            errors.Add(string.Format(ResourceMessagesException.CATALOG_COMPONENT_NOT_FOUND, "Compatibility", row, sku, column));

        return null;
    }

    private static void ThrowIfAny(List<string> errors)
    {
        if (errors.Count > 0)
            throw new ErrorOnValidationException(errors.Distinct().ToList());
    }
}
