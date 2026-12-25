namespace GuiaSimRacing.Communication.Responses;

/// <summary>Produto na listagem, com o que o card precisa: o resumo, o melhor preço e as medidas principais.</summary>
public class ResponseProductCardJson : ResponseProductSummaryJson
{
    /// <summary>
    /// Menor preço à vista entre os anúncios ativos, em estoque, atualizados e sem suspeita.
    /// Null se nenhum anúncio atende.
    /// </summary>
    public ResponseBestPriceJson? BestPrice { get; set; }

    /// <summary>Torque de pico da base, em Nm. Null se o produto não tem base.</summary>
    public decimal? PeakTorqueNm { get; set; }

    /// <summary>Capacidade da célula de carga do freio, em kg. Null se o produto não tem.</summary>
    public decimal? LoadCellCapacityKg { get; set; }
}
