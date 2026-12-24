using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

/// <summary>Produto dentro da comparação, com os dados para montar a tabela de especificações.</summary>
public class ResponseComparisonProductJson : ResponseProductSummaryJson
{
    public decimal? WeightKg { get; set; }
    public List<ConnectionType> Connections { get; set; } = [];
    public string? LevelNotes { get; set; }

    /// <summary>
    /// Componentes do produto, com a ficha de cada um. Aqui a lista de compatibilidades vem sempre
    /// vazia; ela está no detalhe do produto.
    /// </summary>
    public List<ResponseProductComponentJson> Components { get; set; } = [];
}
