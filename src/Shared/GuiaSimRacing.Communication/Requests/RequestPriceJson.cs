namespace GuiaSimRacing.Communication.Requests;

/// <summary>Preço visto na loja, em reais.</summary>
public class RequestPriceJson
{
    /// <summary>Preço à vista (PIX ou boleto).</summary>
    public decimal CashPrice { get; set; }

    /// <summary>Valor total parcelado. Se vier, installmentCount também é obrigatório.</summary>
    public decimal? InstallmentPrice { get; set; }

    public short? InstallmentCount { get; set; }

    /// <summary>0 é frete grátis; sem valor é frete desconhecido.</summary>
    public decimal? ShippingPrice { get; set; }

    /// <summary>Sem valor, considera em estoque.</summary>
    public bool InStock { get; set; } = true;

    /// <summary>
    /// Quem vende, obrigatório em marketplace (se for o próprio site, o nome dele). Em loja própria é ignorado.
    /// </summary>
    public string? SoldBy { get; set; }

    /// <summary>Quando o preço foi visto. Sem valor, é agora.</summary>
    public DateTimeOffset? CollectedAt { get; set; }
}
