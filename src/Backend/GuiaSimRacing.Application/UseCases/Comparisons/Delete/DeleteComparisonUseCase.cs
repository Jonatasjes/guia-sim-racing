using GuiaSimRacing.Domain.Repositories.Comparison;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Comparisons.Delete;

/// <summary>Exclui a comparação. Os produtos continuam existindo.</summary>
public class DeleteComparisonUseCase : IDeleteComparisonUseCase
{
    private readonly IComparisonWriteOnlyRepository _repository;

    public DeleteComparisonUseCase(IComparisonWriteOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task Execute(Guid id)
    {
        var deleted = await _repository.DeleteById(id);

        if (deleted == false)
            throw new NotFoundException(ResourceMessagesException.COMPARISON_NOT_FOUND);
    }
}
