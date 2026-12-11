using GuiaSimRacing.Communication.Requests;

namespace GuiaSimRacing.Application.UseCases.Categories.Update;

public interface IUpdateCategoryUseCase
{
    Task Execute(Guid id, RequestCategoryJson request);
}
