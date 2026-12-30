using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Setup;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Setups.GetById;

/// <summary>Busca o setup para edição no admin, publicado ou não.</summary>
public class GetSetupByIdUseCase : IGetSetupByIdUseCase
{
    private readonly ISetupReadOnlyRepository _repository;
    private readonly SetupResponseBuilder _responseBuilder;

    public GetSetupByIdUseCase(ISetupReadOnlyRepository repository, SetupResponseBuilder responseBuilder)
    {
        _repository = repository;
        _responseBuilder = responseBuilder;
    }

    public async Task<ResponseSetupJson> Execute(Guid id)
    {
        var setup = await _repository.GetById(id)
            ?? throw new NotFoundException(ResourceMessagesException.SETUP_NOT_FOUND);

        return await _responseBuilder.Build(setup, withIssues: true);
    }
}
