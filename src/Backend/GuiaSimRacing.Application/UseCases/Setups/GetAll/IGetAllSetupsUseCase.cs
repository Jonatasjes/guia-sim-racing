using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Setups.GetAll;

public interface IGetAllSetupsUseCase
{
    Task<List<ResponseSetupSummaryJson>> Execute(bool onlyVisible);
}
