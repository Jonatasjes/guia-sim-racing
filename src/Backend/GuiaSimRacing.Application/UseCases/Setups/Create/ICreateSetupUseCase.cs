using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Setups.Create;

public interface ICreateSetupUseCase
{
    Task<ResponseSetupJson> Execute(RequestSetupJson request);
}
