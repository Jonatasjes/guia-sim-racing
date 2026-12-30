using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Setups.GetBySlug;

public interface IGetSetupBySlugUseCase
{
    Task<ResponseSetupJson> Execute(string slug);
}
