using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Components.Filter;

public interface IFilterComponentsUseCase
{
    Task<ResponseListPaginatedJson<ResponseComponentSummaryJson>> Execute(int page, int pageSize, string? search, ComponentType? componentType);
}
