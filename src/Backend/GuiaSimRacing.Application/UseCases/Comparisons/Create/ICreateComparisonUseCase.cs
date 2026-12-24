using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;

namespace GuiaSimRacing.Application.UseCases.Comparisons.Create;

public interface ICreateComparisonUseCase
{
    Task<ResponseComparisonJson> Execute(RequestComparisonJson request);
}
