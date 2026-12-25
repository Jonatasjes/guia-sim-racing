namespace GuiaSimRacing.Domain.Repositories.User;

public interface IUserUpdateOnlyRepository
{
    /// <summary>O usuário, com rastreamento. Null se não existir.</summary>
    Task<Entities.User?> GetById(Guid id);

    /// <summary>
    /// Conta uma falha antes de a senha ser conferida. Grava na hora, sem esperar o Commit.
    /// </summary>
    /// <returns>
    /// false se outra tentativa foi contada depois que o usuário foi lido. Sem isso, várias
    /// tentativas ao mesmo tempo contariam como uma só.
    /// </returns>
    Task<bool> TryRegisterFailedAttempt(Entities.User user, DateTime? lockedUntil);

    /// <summary>Zera as falhas e o bloqueio. Grava na hora, sem esperar o Commit.</summary>
    Task ClearFailedAttempts(Guid id);
}
