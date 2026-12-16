using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Product;

namespace GuiaSimRacing.Application.UseCases.Products.GetPaginated;

public class GetPaginatedProductsUseCase : IGetPaginatedProductsUseCase
{
    private const int DEFAULT_PAGE_SIZE = 10;
    private const int MAX_PAGE_SIZE = 100;

    private readonly IProductReadOnlyRepository _repository;

    public GetPaginatedProductsUseCase(IProductReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResponseListPaginatedJson<ResponseProductSummaryJson>> Execute(int page, int pageSize)
    {
        if (page <= 0)
            page = 1;

        if (pageSize <= 0)
            pageSize = DEFAULT_PAGE_SIZE;

        if (pageSize > MAX_PAGE_SIZE)
            pageSize = MAX_PAGE_SIZE;

        var (totalCount, items) = await _repository.GetPaginated(page, pageSize);

        return new ResponseListPaginatedJson<ResponseProductSummaryJson>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items.Select(product => product.ToSummaryResponse()).ToList()
        };
    }
}
