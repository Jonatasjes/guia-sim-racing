using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Components.Filter;

public interface IFilterComponentsUseCase
{
    Task<ResponseListPaginatedJson<ResponseComponentSummaryJson>> Execute(int page, int pageSize, RequestFilterComponentsJson request);
}
