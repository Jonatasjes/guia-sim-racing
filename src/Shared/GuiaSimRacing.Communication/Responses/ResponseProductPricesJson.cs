namespace GuiaSimRacing.Communication.Responses;

/// <summary>Preços do produto, com todos os anúncios.</summary>
public class ResponseProductPricesJson : ResponseProductPricingJson
{
    /// <summary>
    /// Anúncios por situação (os atuais primeiro, os inativos por último) e, dentro dela, do mais barato
    /// para o mais caro.
    /// </summary>
    public List<ResponseListingJson> Listings { get; set; } = [];
}
