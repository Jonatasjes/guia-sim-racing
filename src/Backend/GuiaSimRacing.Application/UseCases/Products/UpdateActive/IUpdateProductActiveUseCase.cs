using GuiaSimRacing.Communication.Requests;

namespace GuiaSimRacing.Application.UseCases.Products.UpdateActive;

public interface IUpdateProductActiveUseCase
{
    Task Execute(Guid productId, RequestUpdateProductActiveJson request);
}
