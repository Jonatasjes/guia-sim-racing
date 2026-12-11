namespace GuiaSimRacing.Application.UseCases.Categories.Delete;

public interface IDeleteCategoryUseCase
{
    Task Execute(Guid id);
}
