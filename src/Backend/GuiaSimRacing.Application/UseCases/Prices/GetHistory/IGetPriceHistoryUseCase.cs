using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Prices.GetHistory;

public interface IGetPriceHistoryUseCase
{
    /// <param name="onlyVisible">true: só o que o site pode mostrar a um visitante.</param>
    Task<List<ResponsePriceHistoryJson>> Execute(Guid productId, int days, bool onlyVisible);
}
