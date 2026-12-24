namespace GuiaSimRacing.Communication.Requests;

public class RequestUpdateProductNotesJson
{
    /// <summary>Visão geral do produto, em texto simples (quebras de linha são mantidas). Vazio ou null remove.</summary>
    public string? Notes { get; set; }
}
