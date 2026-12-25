using System.Text;

namespace GuiaSimRacing.Api.Security;

public class JwtSettings
{
    public const string SECTION = "Jwt";
    public const string ISSUER = "guia-sim-racing-api";
    public const string AUDIENCE = "guia-sim-racing-admin";

    private const int MIN_KEY_BYTES = 32;

    /// <summary>Segredo que assina os tokens. Fica fora do repositório (ver README).</summary>
    public string SigningKey { get; set; } = string.Empty;

    public int ExpirationMinutes { get; set; } = 480;

    /// <summary>Validade do token que só troca a senha temporária.</summary>
    public int PasswordChangeExpirationMinutes { get; set; } = 15;

    /// <summary>Lê a seção Jwt e impede a API de subir sem um segredo forte.</summary>
    public static JwtSettings Load(IConfiguration configuration)
    {
        var settings = configuration.GetSection(SECTION).Get<JwtSettings>() ?? new JwtSettings();

        if (Encoding.UTF8.GetByteCount(settings.SigningKey) < MIN_KEY_BYTES)
            throw new InvalidOperationException(
                $"Configure Jwt:SigningKey com pelo menos {MIN_KEY_BYTES} caracteres aleatórios " +
                "(user-secrets em desenvolvimento, variável Jwt__SigningKey em produção). Veja a seção Segredos do README.");

        return settings;
    }
}
