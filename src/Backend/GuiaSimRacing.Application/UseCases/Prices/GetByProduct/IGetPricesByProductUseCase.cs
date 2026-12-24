using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Prices.GetByProduct;

public interface IGetPricesByProductUseCase
{
    Task<ResponseProductPricesJson> Execute(Guid productId);
}
