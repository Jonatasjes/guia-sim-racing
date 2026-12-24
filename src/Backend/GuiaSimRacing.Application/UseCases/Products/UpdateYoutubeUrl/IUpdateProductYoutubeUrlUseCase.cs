using GuiaSimRacing.Communication.Requests;

namespace GuiaSimRacing.Application.UseCases.Products.UpdateYoutubeUrl;

public interface IUpdateProductYoutubeUrlUseCase
{
    Task Execute(Guid productId, RequestUpdateYoutubeUrlJson request);
}
