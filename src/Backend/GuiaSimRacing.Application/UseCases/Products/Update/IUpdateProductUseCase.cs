using GuiaSimRacing.Communication.Requests;

namespace GuiaSimRacing.Application.UseCases.Products.Update;

public interface IUpdateProductUseCase
{
    Task Execute(Guid id, RequestProductJson request);
}
