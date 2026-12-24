namespace GuiaSimRacing.Application.UseCases.Comparisons.Delete;

public interface IDeleteComparisonUseCase
{
    Task Execute(Guid id);
}
