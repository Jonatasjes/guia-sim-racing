using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.User;
using GuiaSimRacing.Domain.Security;

namespace GuiaSimRacing.Application.UseCases.Auth;

/// <summary>Confere a senha e controla as tentativas. Usado no login e na troca de senha.</summary>
public class CredentialVerifier
{
    private readonly IUserUpdateOnlyRepository _repository;
    private readonly IPasswordHasher _passwordHasher;

    public CredentialVerifier(IUserUpdateOnlyRepository repository, IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    /// <param name="user">Null quando o e-mail não existe.</param>
    public async Task<bool> IsValid(User? user, string password)
    {
        var now = DateTime.UtcNow;

        // A tentativa é contada antes de conferir a senha, e só segue quem conseguiu contar a sua.
        var canTry = user is not null
            && user.IsLocked(now) == false
            && await _repository.TryRegisterFailedAttempt(user, user.GetLockForNextFailure(now));

        // Sem tentativa válida, confere mesmo assim contra um hash falso, para demorar igual.
        var matches = _passwordHasher.Verify(password, canTry ? user!.PasswordHash : null);

        if (matches == false)
            return false;

        await _repository.ClearFailedAttempts(user!.Id);

        return true;
    }
}
