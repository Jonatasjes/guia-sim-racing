using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Components.GetById;

public interface IGetComponentByIdUseCase
{
    Task<ResponseComponentDetailJson> Execute(Guid id);
}
