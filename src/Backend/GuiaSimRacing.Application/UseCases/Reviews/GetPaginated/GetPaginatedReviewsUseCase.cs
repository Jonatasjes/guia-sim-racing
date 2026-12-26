using GuiaSimRacing.Application.UseCases.Products;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Product;

namespace GuiaSimRacing.Application.UseCases.Reviews.GetPaginated;

/// <summary>Lista os reviews dos produtos ativados, do mais novo para o mais antigo.</summary>
public class GetPaginatedReviewsUseCase : IGetPaginatedReviewsUseCase
{
    private const int DEFAULT_PAGE_SIZE = 10;
    private const int MAX_PAGE_SIZE = 100;

    private readonly IProductReadOnlyRepository _repository;

    public GetPaginatedReviewsUseCase(IProductReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResponseListPaginatedJson<ResponseProductReviewJson>> Execute(int page, int pageSize)
    {
        if (page <= 0)
            page = 1;

        if (pageSize <= 0)
            pageSize = DEFAULT_PAGE_SIZE;

        if (pageSize > MAX_PAGE_SIZE)
            pageSize = MAX_PAGE_SIZE;

        var (totalCount, items) = await _repository.GetReviewed(page, pageSize);

        return new ResponseListPaginatedJson<ResponseProductReviewJson>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items.Select(product => product.ToReviewResponse()).ToList()
        };
    }
}
