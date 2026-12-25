namespace GuiaSimRacing.Domain.Repositories.User;

public interface IUserReadOnlyRepository
{
    /// <summary>Compara sem diferenciar maiúsculas. Sem rastreamento; null se não existir.</summary>
    Task<Entities.User?> GetByEmail(string email);
}
