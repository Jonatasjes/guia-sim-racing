using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Products.Filter;

public interface IFilterProductsUseCase
{
    /// <param name="request">Filtros; null traz todos os produtos.</param>
    Task<ResponseListPaginatedJson<ResponseProductSummaryJson>> Execute(int page, int pageSize, RequestFilterProductJson? request);
}
