using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Home;

public interface IGetHomeUseCase
{
    Task<ResponseHomeJson> Execute();
}
