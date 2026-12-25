using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Auth.Login;

public interface ILoginUseCase
{
    Task<ResponseAccessTokenJson> Execute(RequestLoginJson request);
}
