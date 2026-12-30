using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Setups.Update;

public interface IUpdateSetupUseCase
{
    Task<ResponseSetupJson> Execute(Guid id, RequestSetupJson request);
}
