using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Comparisons.GetPaginated;

public interface IGetPaginatedComparisonsUseCase
{
    Task<ResponseListPaginatedJson<ResponseComparisonSummaryJson>> Execute(int page, int pageSize, Guid? productId);
}
