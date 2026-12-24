namespace GuiaSimRacing.Domain.Entities;

/// <summary>Preço de um anúncio no momento em que foi coletado. Valores em reais.</summary>
public class PriceSnapshot : EntityBase
{
    public Guid ListingId { get; set; }
    public Listing Listing { get; set; } = null!;

    /// <summary>Quando o preço foi visto na loja, em UTC.</summary>
    public DateTime CollectedAt { get; set; }

    /// <summary>Preço à vista (PIX ou boleto). É o único usado no melhor preço e na média.</summary>
    public decimal CashPrice { get; set; }

    /// <summary>Valor total parcelado.</summary>
    public decimal? InstallmentPrice { get; set; }
    public short? InstallmentCount { get; set; }

    /// <summary>0 é frete grátis; null é frete desconhecido.</summary>
    public decimal? ShippingPrice { get; set; }
    public bool InStock { get; set; } = true;

    /// <summary>
    /// Quem vendia no marketplace nessa data (pode ser o próprio site). Fica no preço, e não no anúncio,
    /// porque o vendedor muda com o tempo no mesmo link. Null em loja própria.
    /// </summary>
    public string? SoldBy { get; set; }

    /// <summary>Preço suspeito que foi conferido no admin e está certo.</summary>
    public bool IsConfirmed { get; set; }
}
