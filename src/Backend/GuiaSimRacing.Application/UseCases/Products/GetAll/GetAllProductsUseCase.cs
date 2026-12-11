using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Product;
using Mapster;

namespace GuiaSimRacing.Application.UseCases.Products.GetAll;

public class GetAllProductsUseCase : IGetAllProductsUseCase
{
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;

    private readonly IProductReadOnlyRepository _repository;

    public GetAllProductsUseCase(IProductReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResponseListPaginatedJson<ResponseProductSummaryJson>> Execute(int page, int pageSize)
    {
        if (page <= 0)
            page = 1;

        if (pageSize <= 0)
            pageSize = DefaultPageSize;

        if (pageSize > MaxPageSize)
            pageSize = MaxPageSize;

        var (totalCount, items) = await _repository.GetAll(page, pageSize);

        return new ResponseListPaginatedJson<ResponseProductSummaryJson>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items.Adapt<List<ResponseProductSummaryJson>>()
        };
    }
}
