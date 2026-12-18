namespace GuiaSimRacing.Communication.Responses;

public class ResponseImagesJson
{
    /// <summary>Imagem principal (a primeira de <see cref="ImageUrls"/>). Null se não houver imagem.</summary>
    public string? MainImageUrl { get; set; }

    /// <summary>Todas as imagens, na ordem de exibição.</summary>
    public List<string> ImageUrls { get; set; } = [];
}
