using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.User;
using GuiaSimRacing.Domain.Security;

namespace Validators.Tests.Auth;

/// <summary>Um usuário em memória, com senha "temporaria" e o hash trocado por um prefixo.</summary>
internal sealed class FakeUsers : IUserReadOnlyRepository, IUserUpdateOnlyRepository, IPasswordHasher, IAccessTokenGenerator, IUnitOfWork
{
    public const string PASSWORD = "temporaria";

    public User User { get; } = new() { Email = "admin@guia.com", PasswordHash = "hash:" + PASSWORD, MustChangePassword = true };

    /// <summary>Simula outra tentativa contada ao mesmo tempo.</summary>
    public bool LosesRace { get; set; }
    public int Commits { get; private set; }

    public Task<User?> GetByEmail(string email) =>
        Task.FromResult(email.Equals(User.Email, StringComparison.OrdinalIgnoreCase) ? User : null);

    public Task<User?> GetById(Guid id) => Task.FromResult(id == User.Id ? User : null);

    public Task<bool> TryRegisterFailedAttempt(User user, DateTime? lockedUntil)
    {
        if (LosesRace)
            return Task.FromResult(false);

        User.FailedLoginAttempts++;
        User.LockedUntil = lockedUntil;

        return Task.FromResult(true);
    }

    public Task ClearFailedAttempts(Guid id)
    {
        User.FailedLoginAttempts = 0;
        User.LockedUntil = null;

        return Task.CompletedTask;
    }

    public string Hash(string password) => "hash:" + password;

    public bool Verify(string password, string? hash) => hash == Hash(password);

    public AccessToken Generate(User user) => new(user.MustChangePassword ? "password-change" : "admin", DateTime.UtcNow);

    public Task Commit()
    {
        Commits++;

        return Task.CompletedTask;
    }
}
