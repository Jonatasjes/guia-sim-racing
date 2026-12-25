using GuiaSimRacing.Application.UseCases.Products;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Repositories.Component;
using GuiaSimRacing.Domain.Repositories.Product;
using CommunicationEnums = GuiaSimRacing.Communication.Enums;
using DomainEnums = GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Application.UseCases.Components.Filter;

/// <summary>Listagem paginada dos componentes, com busca e filtro por tipo.</summary>
public class FilterComponentsUseCase : IFilterComponentsUseCase
{
    private const int DEFAULT_PAGE_SIZE = 10;
    private const int MAX_PAGE_SIZE = 100;
    private const int MAX_SEARCH_LENGTH = 100;

    private readonly IComponentReadOnlyRepository _componentRepository;
    private readonly IProductReadOnlyRepository _productRepository;

    public FilterComponentsUseCase(IComponentReadOnlyRepository componentRepository, IProductReadOnlyRepository productRepository)
    {
        _componentRepository = componentRepository;
        _productRepository = productRepository;
    }

    public async Task<ResponseListPaginatedJson<ResponseComponentSummaryJson>> Execute(
        int page, int pageSize, RequestFilterComponentsJson request)
    {
        var search = request.Search;

        if (page <= 0)
            page = 1;

        if (pageSize <= 0)
            pageSize = DEFAULT_PAGE_SIZE;

        if (pageSize > MAX_PAGE_SIZE)
            pageSize = MAX_PAGE_SIZE;

        // Busca longa demais não acha nada e só pesa no ILIKE.
        if (search is { Length: > MAX_SEARCH_LENGTH })
            search = search[..MAX_SEARCH_LENGTH];

        // Tipo desconhecido na query (ex.: ?componentType=99) é ignorado em vez de virar erro.
        var type = request.ComponentType is { } value && Enum.IsDefined(value) ? (DomainEnums.ComponentType?)value : null;

        var filter = new ComponentFilterDto
        {
            Search = search,
            ComponentType = type,
            HasImages = request.HasImages,
            OnlyInKits = request.OnlyInKits
        };
        var (totalCount, items) = await _componentRepository.GetPaginated(page, pageSize, filter);

        var standaloneProducts = await _productRepository.GetStandaloneProductsByComponentIds(
            items.Select(item => item.Component.Id).ToList());

        return new ResponseListPaginatedJson<ResponseComponentSummaryJson>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items.Select(item => new ResponseComponentSummaryJson
            {
                Id = item.Component.Id,
                ProductId = standaloneProducts.GetValueOrDefault(item.Component.Id)?.Id,
                Sku = item.Component.Sku,
                ComponentType = (CommunicationEnums.ComponentType)item.Component.ComponentType,
                Brand = item.Component.Brand,
                Model = item.Component.Model,
                Series = item.Component.Series,
                Status = (CommunicationEnums.CatalogStatus)item.Component.Status,
                MainImageUrl = item.Component.ImageUrls.FirstOrDefault(),
                ImageCount = item.Component.ImageUrls.Count,
                ProductCount = item.ProductCount,
                CompatibilityCount = item.CompatibilityCount
            }).ToList()
        };
    }
}
