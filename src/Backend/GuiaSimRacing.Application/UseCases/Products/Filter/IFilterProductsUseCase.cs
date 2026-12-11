using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Products.Filter;

public interface IFilterProductsUseCase
{
    Task<ResponseListPaginatedJson<ResponseProductSummaryJson>> Execute(int page, int pageSize, RequestFilterProductJson? request);
}
