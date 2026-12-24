using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Catalog;
using CommunicationEnums = GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Application.UseCases.Catalog.Summary;

/// <summary>Totais do catálogo para o painel inicial do admin.</summary>
public class GetCatalogSummaryUseCase : IGetCatalogSummaryUseCase
{
    private readonly ICatalogSummaryReadOnlyRepository _repository;

    public GetCatalogSummaryUseCase(ICatalogSummaryReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResponseCatalogSummaryJson> Execute()
    {
        var summary = await _repository.GetSummary();

        return new ResponseCatalogSummaryJson
        {
            TotalProducts = summary.TotalProducts,
            TotalComponents = summary.TotalComponents,
            TotalCompatibilities = summary.TotalCompatibilities,
            ProductsWithoutImages = summary.ProductsWithoutImages,
            ProductsByType = summary.ProductsByType
                .Select(pair => new ResponseProductTypeCountJson
                {
                    ProductType = (CommunicationEnums.ProductType)pair.Key,
                    Count = pair.Value,
                })
                .ToList(),
            ProductsByBrand = summary.ProductsByBrand
                .Select(group => new ResponseBrandCountJson { Brand = group.Brand, Count = group.Count })
                .ToList(),
            LastImportAt = summary.LastImportAt,
        };
    }
}
