namespace GuiaSimRacing.Communication.Responses;

public class ResponseAccessTokenJson
{
    /// <summary>JWT para enviar no header Authorization, como Bearer.</summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>Data (UTC) em que o token expira.</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>true: a senha é temporária e o token só serve para trocá-la.</summary>
    public bool MustChangePassword { get; set; }
}
