using GuiaSimRacing.Communication.Requests;

namespace GuiaSimRacing.Application.UseCases.Products.Patch;

public interface IPatchProductUseCase
{
    Task Execute(Guid id, RequestPatchProductJson request);
}
