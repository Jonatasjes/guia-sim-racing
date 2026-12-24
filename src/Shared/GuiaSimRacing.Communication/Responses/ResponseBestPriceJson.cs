namespace GuiaSimRacing.Communication.Responses;

public class ResponseBestPriceJson
{
    public Guid ListingId { get; set; }
    public Guid SellerId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;

    /// <summary>Preço à vista, sem o frete.</summary>
    public decimal CashPrice { get; set; }

    /// <summary>0 é frete grátis; null é frete desconhecido.</summary>
    public decimal? ShippingPrice { get; set; }

    /// <summary>Quando o preço foi visto na loja, em UTC.</summary>
    public DateTime CollectedAt { get; set; }
}
