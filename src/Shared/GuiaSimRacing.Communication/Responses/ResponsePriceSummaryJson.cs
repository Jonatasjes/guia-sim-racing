namespace GuiaSimRacing.Communication.Responses;

public class ResponsePriceSummaryJson
{
    /// <summary>Produtos com melhor preço no momento.</summary>
    public int ProductsWithPrice { get; set; }

    /// <summary>Produtos sem nenhum anúncio ativo.</summary>
    public int ProductsWithoutListings { get; set; }

    public int OutdatedListings { get; set; }
    public int SuspiciousListings { get; set; }

    /// <summary>Data (UTC) do preço mais recente. Null se nunca houve coleta.</summary>
    public DateTime? LastCollectedAt { get; set; }
}
