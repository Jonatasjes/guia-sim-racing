using System.Security.Claims;

namespace GuiaSimRacing.Api.Security;

/// <summary>
/// Todo endpoint exige o escopo do admin, mesmo sem [Authorize]. As exceções são marcadas uma a uma:
/// [AllowAnonymous] no que o site mostra e no login, e as políticas abaixo.
/// </summary>
public static class AuthPolicies
{
    /// <summary>Também aceita o token de quem entrou com senha temporária.</summary>
    public const string PASSWORD_CHANGE = "PasswordChange";

    /// <summary>Também aceita a chave da coleta automática de preços.</summary>
    public const string PRICE_COLLECTION = "PriceCollection";

    public const string SCOPE_CLAIM = "scope";
    public const string ADMIN_SCOPE = "admin";
    public const string PASSWORD_CHANGE_SCOPE = "password-change";
    public const string PRICE_COLLECTION_SCOPE = "price-collection";

    /// <summary>Nos endpoints abertos ao site: false é visitante, que só vê o que está visível.</summary>
    public static bool IsAdmin(this ClaimsPrincipal user) => user.HasClaim(SCOPE_CLAIM, ADMIN_SCOPE);
}
