namespace GuiaSimRacing.Communication.Responses;

public class ResponseBestPriceJson
{
    public Guid ListingId { get; set; }
    public Guid SellerId { get; set; }
    public string SellerName { get; set; } = string.Empty;

    /// <summary>Quem vende no marketplace (pode ser o próprio site). Null em loja própria ou se não foi informado.</summary>
    public string? SoldBy { get; set; }
    public string Url { get; set; } = string.Empty;

    /// <summary>Link de afiliado. Null se não foi cadastrado; aí o site usa o url.</summary>
    public string? AffiliateUrl { get; set; }

    /// <summary>Preço à vista, sem o frete.</summary>
    public decimal CashPrice { get; set; }

    /// <summary>Valor total parcelado. Null se não foi informado.</summary>
    public decimal? InstallmentPrice { get; set; }
    public short? InstallmentCount { get; set; }

    /// <summary>0 é frete grátis; null é frete desconhecido.</summary>
    public decimal? ShippingPrice { get; set; }

    /// <summary>Quando o preço foi visto na loja, em UTC.</summary>
    public DateTime CollectedAt { get; set; }
}
