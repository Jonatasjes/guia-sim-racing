namespace GuiaSimRacing.Communication.Requests;

public class RequestAddImagesJson
{
    /// <summary>Links das imagens, na ordem em que devem entrar no fim da lista.</summary>
    public List<string> ImageUrls { get; set; } = [];
}
