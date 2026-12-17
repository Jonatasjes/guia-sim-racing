using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Products.GetById;

public interface IGetProductByIdUseCase
{
    Task<ResponseProductJson> Execute(Guid id);
}
