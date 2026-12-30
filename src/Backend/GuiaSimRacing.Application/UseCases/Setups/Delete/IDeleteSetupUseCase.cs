namespace GuiaSimRacing.Application.UseCases.Setups.Delete;

public interface IDeleteSetupUseCase
{
    Task Execute(Guid id);
}
