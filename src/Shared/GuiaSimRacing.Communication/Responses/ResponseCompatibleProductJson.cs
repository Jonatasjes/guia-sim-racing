namespace GuiaSimRacing.Communication.Responses;

/// <summary>Produto que vem com alguma peça compatível, avulsa ou num kit.</summary>
public class ResponseCompatibleProductJson : ResponseProductSummaryJson
{
    /// <summary>Quais das peças citadas nas compatibilidades vêm neste produto.</summary>
    public List<Guid> ComponentIds { get; set; } = [];
}
