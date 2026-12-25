using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Comparisons.GetPaginated;

public interface IGetPaginatedComparisonsUseCase
{
    /// <param name="onlyVisible">true: só o que o site pode mostrar a um visitante.</param>
    Task<ResponseListPaginatedJson<ResponseComparisonSummaryJson>> Execute(int page, int pageSize, Guid? productId, bool onlyVisible);
}
