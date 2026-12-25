using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;

namespace GuiaSimRacing.Api.Security;

public class CollectionKeyOptions : AuthenticationSchemeOptions
{
    /// <summary>Vazia: a coleta automática fica sem acesso.</summary>
    public string ApiKey { get; set; } = string.Empty;
}

/// <summary>Identifica o worker de preços pela chave no header X-Api-Key.</summary>
public class CollectionKeyHandler : AuthenticationHandler<CollectionKeyOptions>
{
    public const string SCHEME = "CollectionKey";
    public const string HEADER = "X-Api-Key";
    public const string SETTING = "Collection:ApiKey";
    public const int MIN_KEY_BYTES = 32;

    public CollectionKeyHandler(IOptionsMonitor<CollectionKeyOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var received = Request.Headers[HEADER].ToString();

        if (received.Length == 0)
            return Task.FromResult(AuthenticateResult.NoResult());

        if (Options.ApiKey.Length == 0 || IsSameKey(received, Options.ApiKey) == false)
            return Task.FromResult(AuthenticateResult.Fail("Chave da coleta inválida."));

        var identity = new ClaimsIdentity([new Claim(AuthPolicies.SCOPE_CLAIM, AuthPolicies.PRICE_COLLECTION_SCOPE)], SCHEME);

        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SCHEME)));
    }

    // Leva o mesmo tempo com qualquer chave, para a demora não dar pista de quantos caracteres acertou.
    private static bool IsSameKey(string received, string expected) =>
        CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(received)),
            SHA256.HashData(Encoding.UTF8.GetBytes(expected)));
}
