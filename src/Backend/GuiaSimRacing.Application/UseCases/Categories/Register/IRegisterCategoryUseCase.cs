using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Categories.Register;

public interface IRegisterCategoryUseCase
{
    Task<ResponseRegisteredCategoryJson> Execute(RequestCategoryJson request);
}
