namespace GuiaSimRacing.Worker.Settings;

/// <summary>Credenciais do aplicativo criado no portal de developers. Ficam nos user-secrets, nunca no appsettings.</summary>
public class MercadoLivreSettings
{
    public string ApiUrl { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
}
