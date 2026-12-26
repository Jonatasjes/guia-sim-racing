namespace GuiaSimRacing.Communication.Responses;

public class ResponseComparisonJson : ResponseComparisonSummaryJson
{
    /// <summary>Texto da comparação, em HTML.</summary>
    public string? Content { get; set; }

    /// <summary>Link do vídeo da comparação no YouTube.</summary>
    public string? YoutubeUrl { get; set; }
}
