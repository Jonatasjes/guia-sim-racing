using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Prices.GetByProduct;

public interface IGetPricesByProductUseCase
{
    /// <param name="onlyVisible">true: só o que o site pode mostrar a um visitante.</param>
    Task<ResponseProductPricesJson> Execute(Guid productId, bool onlyVisible);
}
