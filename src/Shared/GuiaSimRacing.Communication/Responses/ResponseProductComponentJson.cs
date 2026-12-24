namespace GuiaSimRacing.Communication.Responses;

/// <summary>Componente dentro de um produto: os dados da peça mais a quantidade.</summary>
public class ResponseProductComponentJson : ResponseComponentJson
{
    /// <summary>Quantas unidades desse componente vêm no produto.</summary>
    public short Quantity { get; set; }
}
