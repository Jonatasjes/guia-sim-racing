using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Comparison;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Comparisons.GetById;

/// <summary>Busca a comparação para edição no admin, publicada ou não.</summary>
public class GetComparisonByIdUseCase : IGetComparisonByIdUseCase
{
    private readonly IComparisonReadOnlyRepository _repository;

    public GetComparisonByIdUseCase(IComparisonReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResponseComparisonJson> Execute(Guid id)
    {
        var comparison = await _repository.GetById(id)
            ?? throw new NotFoundException(ResourceMessagesException.COMPARISON_NOT_FOUND);

        return comparison.ToResponse();
    }
}
