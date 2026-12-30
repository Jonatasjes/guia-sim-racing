namespace GuiaSimRacing.Communication.Responses;

/// <summary>Produto opcional do setup: outra opção para uma peça ou algo para comprar depois.</summary>
public class ResponseSetupOptionJson
{
    public ResponseProductCardJson Product { get; set; } = new();

    /// <summary>Quando vale a pena. Null se não foi informado.</summary>
    public string? Note { get; set; }
}
