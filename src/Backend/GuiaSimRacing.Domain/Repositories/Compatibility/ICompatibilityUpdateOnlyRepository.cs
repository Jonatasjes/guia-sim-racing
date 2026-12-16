namespace GuiaSimRacing.Domain.Repositories.Compatibility;

public interface ICompatibilityUpdateOnlyRepository
{
    /// <summary>Carrega todas as compatibilidades com rastreamento.</summary>
    Task<List<Entities.Compatibility>> GetAll();
}
