namespace GuiaSimRacing.Domain.Security;

public interface IPasswordHasher
{
    string Hash(string password);

    /// <param name="hash">
    /// Null quando não há usuário: o resultado é sempre false, mas leva o mesmo tempo, para a demora
    /// não revelar quais e-mails existem.
    /// </param>
    bool Verify(string password, string? hash);
}
