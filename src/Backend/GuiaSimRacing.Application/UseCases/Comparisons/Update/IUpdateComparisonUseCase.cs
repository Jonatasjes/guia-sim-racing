using GuiaSimRacing.Communication.Requests;

namespace GuiaSimRacing.Application.UseCases.Comparisons.Update;

public interface IUpdateComparisonUseCase
{
    Task Execute(Guid id, RequestComparisonJson request);
}
