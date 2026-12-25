namespace GuiaSimRacing.Domain.Entities;

/// <summary>Quem acessa o admin. Não há cadastro pela API: o usuário é criado direto no banco (ver README).</summary>
public class User : EntityBase
{
    public const int FREE_ATTEMPTS = 5;
    public static readonly TimeSpan MAX_LOCK = TimeSpan.FromMinutes(15);

    /// <summary>Único, sem diferenciar maiúsculas.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Hash BCrypt.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>true: a senha é temporária. O login só dá acesso à troca de senha.</summary>
    public bool MustChangePassword { get; set; }

    /// <summary>Senhas erradas seguidas. Volta a zero quando a senha certa é informada.</summary>
    public int FailedLoginAttempts { get; set; }

    /// <summary>Data (UTC) até quando nenhuma senha é aceita.</summary>
    public DateTime? LockedUntil { get; set; }

    public bool IsLocked(DateTime now) => LockedUntil > now;

    /// <summary>
    /// Bloqueio que passa a valer se a próxima tentativa falhar: nenhum até a quarta, 1 minuto na
    /// quinta, e o dobro a cada nova falha, até <see cref="MAX_LOCK"/>.
    /// </summary>
    public DateTime? GetLockForNextFailure(DateTime now)
    {
        var failures = FailedLoginAttempts + 1;

        if (failures < FREE_ATTEMPTS)
            return null;

        // O limite no expoente evita estourar o número depois de muitas falhas.
        var minutes = Math.Pow(2, Math.Min(failures - FREE_ATTEMPTS, 10));

        return now + TimeSpan.FromMinutes(Math.Min(minutes, MAX_LOCK.TotalMinutes));
    }
}
