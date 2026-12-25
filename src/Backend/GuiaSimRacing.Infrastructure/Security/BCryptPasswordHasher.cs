using GuiaSimRacing.Domain.Security;

namespace GuiaSimRacing.Infrastructure.Security;

/// <summary>BCrypt, o mesmo formato que o pgcrypto gera no banco com crypt() e gen_salt('bf', 12).</summary>
internal sealed class BCryptPasswordHasher : IPasswordHasher
{
    private const int WORK_FACTOR = 12;

    // Hash de um valor aleatório: serve só para gastar o tempo de uma conferência de verdade.
    private static readonly string UNKNOWN_USER_HASH = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString(), WORK_FACTOR);

    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, WORK_FACTOR);

    public bool Verify(string password, string? hash)
    {
        var matches = BCrypt.Net.BCrypt.Verify(password, hash ?? UNKNOWN_USER_HASH);

        return matches && hash is not null;
    }
}
