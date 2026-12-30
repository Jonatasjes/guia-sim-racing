using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories.Setup;

namespace GuiaSimRacing.Application.UseCases.Setups.GetAll;

/// <summary>Lista os setups: todos para o admin, só os visíveis para o site.</summary>
public class GetAllSetupsUseCase : IGetAllSetupsUseCase
{
    private readonly ISetupReadOnlyRepository _repository;
    private readonly SetupResponseBuilder _responseBuilder;

    public GetAllSetupsUseCase(ISetupReadOnlyRepository repository, SetupResponseBuilder responseBuilder)
    {
        _repository = repository;
        _responseBuilder = responseBuilder;
    }

    public async Task<List<ResponseSetupSummaryJson>> Execute(bool onlyVisible)
    {
        var setups = await _repository.GetAll(onlyVisible);

        return await _responseBuilder.Build<ResponseSetupSummaryJson>(setups, withIssues: onlyVisible == false);
    }
}
