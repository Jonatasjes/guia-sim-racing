using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Requests;

public class RequestSellerJson
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Link http/https do site da loja. Opcional.</summary>
    public string? WebsiteUrl { get; set; }

    /// <summary>Marketplace quando o site aceita outros vendedores. Sem valor, é loja própria.</summary>
    public SellerType Type { get; set; }

    /// <summary>false tira os anúncios da loja do melhor preço e da média. Sem valor, a loja fica ativa.</summary>
    public bool IsActive { get; set; } = true;
}
