using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Components.AddImages;

public interface IAddComponentImagesUseCase
{
    /// <returns>As imagens do componente depois da inclusão.</returns>
    Task<ResponseImagesJson> Execute(Guid componentId, RequestAddImagesJson request);
}
