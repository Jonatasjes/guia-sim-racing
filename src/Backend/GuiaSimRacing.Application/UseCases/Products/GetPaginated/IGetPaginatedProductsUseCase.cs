using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Products.GetPaginated;

public interface IGetPaginatedProductsUseCase
{
    Task<ResponseListPaginatedJson<ResponseProductSummaryJson>> Execute(int page, int pageSize);
}
