using GuiaSimRacing.Domain.Repositories.Category;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Categories.Delete;

public class DeleteCategoryUseCase : IDeleteCategoryUseCase
{
    private readonly ICategoryWriteOnlyRepository _repository;

    public DeleteCategoryUseCase(ICategoryWriteOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task Execute(Guid id)
    {
        var deleted = await _repository.DeleteById(id);

        if (deleted == false)
            throw new NotFoundException(ResourceMessagesException.CATEGORY_NOT_FOUND);
    }
}
