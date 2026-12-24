namespace GuiaSimRacing.Communication.Requests;

public class RequestListingJson
{
    public Guid SellerId { get; set; }

    /// <summary>Link http/https da página do produto na loja. Só produto novo: o guia não cobre usados.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>Código do produto na loja. Opcional.</summary>
    public string? SellerProductCode { get; set; }

    /// <summary>false desativa o anúncio sem apagar o histórico. Sem valor, ele fica ativo.</summary>
    public bool IsActive { get; set; } = true;
}
