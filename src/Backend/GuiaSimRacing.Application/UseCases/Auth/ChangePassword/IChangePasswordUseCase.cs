using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Auth.ChangePassword;

public interface IChangePasswordUseCase
{
    Task<ResponseAccessTokenJson> Execute(Guid userId, RequestChangePasswordJson request);
}
