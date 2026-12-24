namespace GuiaSimRacing.Communication.Requests;

public class RequestCollectionErrorJson
{
    /// <summary>O que deu errado (ex.: "Página não encontrada"). Acima de 500 caracteres, é cortado.</summary>
    public string Message { get; set; } = string.Empty;
}
