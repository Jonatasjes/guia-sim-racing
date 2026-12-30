using GuiaSimRacing.Domain.Repositories.Setup;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Setups.Delete;

/// <summary>Exclui o setup. Os produtos continuam existindo.</summary>
public class DeleteSetupUseCase : IDeleteSetupUseCase
{
    private readonly ISetupWriteOnlyRepository _repository;

    public DeleteSetupUseCase(ISetupWriteOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task Execute(Guid id)
    {
        if (await _repository.DeleteById(id) == false)
            throw new NotFoundException(ResourceMessagesException.SETUP_NOT_FOUND);
    }
}
