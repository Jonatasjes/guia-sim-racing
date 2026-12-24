namespace GuiaSimRacing.Communication.Responses;

/// <summary>Produto na visão geral de preços.</summary>
public class ResponseProductPricingJson
{
    public ResponseProductSummaryJson Product { get; set; } = null!;

    /// <summary>
    /// Menor preço à vista entre os anúncios ativos, em estoque, atualizados e sem suspeita.
    /// Null se nenhum anúncio atende.
    /// </summary>
    public ResponseBestPriceJson? BestPrice { get; set; }

    /// <summary>Média do preço de cada loja, com os mesmos anúncios do melhor preço. Null se nenhum atende.</summary>
    public decimal? AveragePrice { get; set; }

    /// <summary>Lojas com anúncio ativo do produto, mesmo sem preço válido.</summary>
    public int SellerCount { get; set; }

    /// <summary>Data (UTC) do preço mais recente entre os anúncios ativos.</summary>
    public DateTime? LastCollectedAt { get; set; }
    public int OutdatedCount { get; set; }
    public int SuspiciousCount { get; set; }
}
