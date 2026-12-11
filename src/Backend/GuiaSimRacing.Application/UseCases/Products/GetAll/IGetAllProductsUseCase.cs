using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Products.GetAll;

public interface IGetAllProductsUseCase
{
    Task<ResponseListPaginatedJson<ResponseProductSummaryJson>> Execute(int page, int pageSize);
}
