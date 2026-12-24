namespace GuiaSimRacing.Communication.Responses;

/// <summary>Histórico de um anúncio: uma linha do gráfico.</summary>
public class ResponsePriceHistoryJson
{
    public Guid ListingId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    /// <summary>Do preço mais antigo para o mais novo.</summary>
    public List<ResponsePriceJson> Prices { get; set; } = [];
}
