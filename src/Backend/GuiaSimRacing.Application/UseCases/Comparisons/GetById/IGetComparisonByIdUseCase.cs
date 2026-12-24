using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Comparisons.GetById;

public interface IGetComparisonByIdUseCase
{
    Task<ResponseComparisonJson> Execute(Guid id);
}
