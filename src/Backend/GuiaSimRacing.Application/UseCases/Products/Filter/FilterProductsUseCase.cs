using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Repositories.Product;
using Mapster;

namespace GuiaSimRacing.Application.UseCases.Products.Filter;

public class FilterProductsUseCase : IFilterProductsUseCase
{
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;

    private readonly IProductReadOnlyRepository _repository;

    public FilterProductsUseCase(IProductReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResponseListPaginatedJson<ResponseProductSummaryJson>> Execute(int page, int pageSize, RequestFilterProductJson? request)
    {
        if (page <= 0)
            page = 1;

        if (pageSize <= 0)
            pageSize = DefaultPageSize;

        if (pageSize > MaxPageSize)
            pageSize = MaxPageSize;

        var filter = request is null ? null : new ProductFilterDto
        {
            Search = request.Search,
            Tiers = request.Tiers?.Distinct().Select(tier => (Domain.Enums.ProductTier)tier).ToList(),
            CategoryIds = request.CategoryIds?.Distinct().ToList()
        };

        var (totalCount, items) = await _repository.Filter(page, pageSize, filter);

        return new ResponseListPaginatedJson<ResponseProductSummaryJson>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items.Adapt<List<ResponseProductSummaryJson>>()
        };
    }
}
