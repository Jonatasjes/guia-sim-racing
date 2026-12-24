using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseListingJson
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid SellerId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public SellerType SellerType { get; set; }
    public string Url { get; set; } = string.Empty;

    /// <summary>Link de afiliado. Null se não foi cadastrado; aí o site usa o url.</summary>
    public string? AffiliateUrl { get; set; }

    public string? SellerProductCode { get; set; }
    public bool IsActive { get; set; }
    public ListingStatus Status { get; set; }

    /// <summary>Preço mais recente. Null se o anúncio ainda não tem preço.</summary>
    public ResponsePriceJson? LatestPrice { get; set; }

    /// <summary>Erro da última coleta. Null se ela deu certo.</summary>
    public string? LastError { get; set; }

    /// <summary>Data (UTC) do erro da última coleta.</summary>
    public DateTime? LastErrorAt { get; set; }
}
