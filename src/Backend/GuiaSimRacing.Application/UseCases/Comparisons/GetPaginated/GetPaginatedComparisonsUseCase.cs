using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Comparison;

namespace GuiaSimRacing.Application.UseCases.Comparisons.GetPaginated;

/// <summary>Lista as comparações para o admin, incluindo rascunhos e pendentes.</summary>
public class GetPaginatedComparisonsUseCase : IGetPaginatedComparisonsUseCase
{
    private const int DEFAULT_PAGE_SIZE = 10;
    private const int MAX_PAGE_SIZE = 100;

    private readonly IComparisonReadOnlyRepository _repository;

    public GetPaginatedComparisonsUseCase(IComparisonReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResponseListPaginatedJson<ResponseComparisonSummaryJson>> Execute(int page, int pageSize, Guid? productId)
    {
        if (page <= 0)
            page = 1;

        if (pageSize <= 0)
            pageSize = DEFAULT_PAGE_SIZE;

        if (pageSize > MAX_PAGE_SIZE)
            pageSize = MAX_PAGE_SIZE;

        var (totalCount, items) = await _repository.GetPaginated(page, pageSize, productId);

        return new ResponseListPaginatedJson<ResponseComparisonSummaryJson>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items.Select(comparison => comparison.ToSummaryResponse()).ToList()
        };
    }
}
