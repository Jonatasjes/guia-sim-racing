namespace GuiaSimRacing.Communication.Responses;

/// <summary>Chamada para o review de um produto. O texto completo vem na busca do produto.</summary>
public class ResponseProductReviewJson : ResponseProductSummaryJson
{
    /// <summary>Data (UTC) em que o review entrou no site. Editar o review não muda a data.</summary>
    public DateTime PublishedAt { get; set; }

    /// <summary>false: o review é só em vídeo.</summary>
    public bool HasText { get; set; }
    public string? YoutubeUrl { get; set; }
}
