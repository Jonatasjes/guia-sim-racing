namespace GuiaSimRacing.Communication.Responses;

/// <summary>Preço coletado, em reais.</summary>
public class ResponsePriceJson
{
    public Guid Id { get; set; }

    /// <summary>Quando o preço foi visto na loja, em UTC.</summary>
    public DateTime CollectedAt { get; set; }

    /// <summary>Preço à vista (PIX ou boleto).</summary>
    public decimal CashPrice { get; set; }

    /// <summary>Valor total parcelado.</summary>
    public decimal? InstallmentPrice { get; set; }
    public short? InstallmentCount { get; set; }

    /// <summary>0 é frete grátis; null é frete desconhecido.</summary>
    public decimal? ShippingPrice { get; set; }
    public bool InStock { get; set; }

    /// <summary>Quem vende no marketplace (pode ser o próprio site). Null em loja própria ou se não foi informado.</summary>
    public string? SoldBy { get; set; }

    /// <summary>true: o preço estava suspeito, foi conferido e está certo.</summary>
    public bool IsConfirmed { get; set; }
}
