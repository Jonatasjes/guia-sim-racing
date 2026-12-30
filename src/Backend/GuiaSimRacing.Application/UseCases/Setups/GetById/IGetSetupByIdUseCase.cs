using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Setups.GetById;

public interface IGetSetupByIdUseCase
{
    Task<ResponseSetupJson> Execute(Guid id);
}
