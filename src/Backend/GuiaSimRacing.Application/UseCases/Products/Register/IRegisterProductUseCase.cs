using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Products.Register;

public interface IRegisterProductUseCase
{
    Task<ResponseRegisteredProductJson> Execute(RequestProductJson request);
}
