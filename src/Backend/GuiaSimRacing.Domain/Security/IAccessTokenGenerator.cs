using GuiaSimRacing.Domain.Entities;

namespace GuiaSimRacing.Domain.Security;

public interface IAccessTokenGenerator
{
    /// <summary>Com senha temporária, o token só dá acesso à troca de senha.</summary>
    AccessToken Generate(User user);
}
