using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Products.AddImages;

public interface IAddProductImagesUseCase
{
    /// <returns>As imagens próprias do produto depois da inclusão.</returns>
    Task<ResponseImagesJson> Execute(Guid productId, RequestAddImagesJson request);
}
