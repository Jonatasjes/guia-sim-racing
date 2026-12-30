namespace GuiaSimRacing.Communication.Requests;

/// <summary>Produto opcional do setup.</summary>
public class RequestSetupOptionJson
{
    public Guid ProductId { get; set; }

    /// <summary>Quando vale a pena (ex.: "Outra opção de cockpit, mais firme"). Opcional.</summary>
    public string? Note { get; set; }
}
