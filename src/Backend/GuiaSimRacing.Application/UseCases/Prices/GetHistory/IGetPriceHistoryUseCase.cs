using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Prices.GetHistory;

public interface IGetPriceHistoryUseCase
{
    Task<List<ResponsePriceHistoryJson>> Execute(Guid productId, int days);
}
