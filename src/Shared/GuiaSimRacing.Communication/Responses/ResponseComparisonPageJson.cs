using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

/// <summary>Tudo o que a página da comparação no site precisa: o texto e a ficha de cada produto.</summary>
public class ResponseComparisonPageJson
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }

    /// <summary>Texto da comparação, em HTML.</summary>
    public string? Content { get; set; }

    /// <summary>Link do vídeo da comparação no YouTube.</summary>
    public string? YoutubeUrl { get; set; }

    /// <summary>Tipo dos produtos comparados (é o mesmo em todos).</summary>
    public ProductType ProductType { get; set; }

    /// <summary>Última vez que a comparação foi salva, em UTC.</summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>Produtos comparados, na ordem de exibição.</summary>
    public List<ResponseComparisonProductJson> Products { get; set; } = [];
}
