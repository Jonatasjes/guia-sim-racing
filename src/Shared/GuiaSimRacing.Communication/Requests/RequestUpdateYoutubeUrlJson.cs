namespace GuiaSimRacing.Communication.Requests;

public class RequestUpdateYoutubeUrlJson
{
    /// <summary>
    /// Link do vídeo de review no YouTube (youtube.com ou youtu.be). Vazio ou null remove o vídeo.
    /// </summary>
    public string? YoutubeUrl { get; set; }
}
