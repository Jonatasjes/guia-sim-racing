using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Setup;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Setups.GetBySlug;

/// <summary>Busca o setup para a página dele no site.</summary>
public class GetSetupBySlugUseCase : IGetSetupBySlugUseCase
{
    private readonly ISetupReadOnlyRepository _repository;
    private readonly SetupResponseBuilder _responseBuilder;

    public GetSetupBySlugUseCase(ISetupReadOnlyRepository repository, SetupResponseBuilder responseBuilder)
    {
        _repository = repository;
        _responseBuilder = responseBuilder;
    }

    public async Task<ResponseSetupJson> Execute(string slug)
    {
        var setup = await _repository.GetVisibleBySlug(slug)
            ?? throw new NotFoundException(ResourceMessagesException.SETUP_NOT_FOUND);

        return await _responseBuilder.Build(setup, withIssues: false);
    }
}
