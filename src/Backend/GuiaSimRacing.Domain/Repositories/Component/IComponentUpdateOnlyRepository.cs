namespace GuiaSimRacing.Domain.Repositories.Component;

public interface IComponentUpdateOnlyRepository
{
    /// <summary>Carrega todos os componentes com rastreamento, para serem alterados e salvos no Commit.</summary>
    Task<List<Entities.Component>> GetAll();

    /// <summary>O componente (já com os dados do seu tipo), com rastreamento. Null se não existir.</summary>
    Task<Entities.Component?> GetById(Guid id);
}
