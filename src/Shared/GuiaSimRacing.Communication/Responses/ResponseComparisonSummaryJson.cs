using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseComparisonSummaryJson
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public ComparisonStatus Status { get; set; }

    /// <summary>
    /// true: a comparação ficou com menos de 2 produtos ativos ou com tipos diferentes (produto excluído,
    /// desativado ou com o tipo alterado) e, mesmo publicada, não aparece no site até ser corrigida.
    /// </summary>
    public bool IsPending { get; set; }

    /// <summary>Última vez que a comparação foi salva, em UTC.</summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>Produtos comparados, na ordem de exibição.</summary>
    public List<ResponseProductSummaryJson> Products { get; set; } = [];
}
