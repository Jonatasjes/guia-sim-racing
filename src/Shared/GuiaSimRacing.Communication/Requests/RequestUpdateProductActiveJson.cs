namespace GuiaSimRacing.Communication.Requests;

public class RequestUpdateProductActiveJson
{
    /// <summary>false esconde o produto do site; true volta a mostrar. Obrigatório.</summary>
    public required bool IsActive { get; set; }
}
