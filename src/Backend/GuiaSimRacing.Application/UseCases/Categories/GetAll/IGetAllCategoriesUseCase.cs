using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Categories.GetAll;

public interface IGetAllCategoriesUseCase
{
    Task<ResponseCategoriesJson> Execute();
}
