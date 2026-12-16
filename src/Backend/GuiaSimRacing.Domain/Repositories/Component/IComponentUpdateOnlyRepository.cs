namespace GuiaSimRacing.Domain.Repositories.Component;

public interface IComponentUpdateOnlyRepository
{
    /// <summary>Carrega todos os componentes com rastreamento, para serem alterados e salvos no Commit.</summary>
    Task<List<Entities.Component>> GetAll();
}
