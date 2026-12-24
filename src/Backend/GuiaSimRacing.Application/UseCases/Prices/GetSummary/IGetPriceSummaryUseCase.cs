using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Prices.GetSummary;

public interface IGetPriceSummaryUseCase
{
    Task<ResponsePriceSummaryJson> Execute();
}
