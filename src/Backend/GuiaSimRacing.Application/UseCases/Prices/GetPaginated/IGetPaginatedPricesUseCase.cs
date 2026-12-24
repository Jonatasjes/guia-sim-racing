using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Prices.GetPaginated;

public interface IGetPaginatedPricesUseCase
{
    Task<ResponseListPaginatedJson<ResponseProductPricingJson>> Execute(int page, int pageSize, RequestFilterPricesJson request);
}
