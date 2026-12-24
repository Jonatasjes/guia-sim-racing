using System.Text.Json.Serialization;

namespace GuiaSimRacing.Worker.Collectors.MercadoLivre;

// Só os campos usados das respostas da API do Mercado Livre.

public record MercadoLivreToken([property: JsonPropertyName("access_token")] string AccessToken);

public record MercadoLivreProduct(
    [property: JsonPropertyName("buy_box_winner")] MercadoLivreOffer? BuyBoxWinner,
    [property: JsonPropertyName("children_ids")] List<string>? ChildrenIds);

public record MercadoLivreOffers(List<MercadoLivreOffer>? Results);

public record MercadoLivreOffer(
    [property: JsonPropertyName("item_id")] string? ItemId,
    [property: JsonPropertyName("seller_id")] long? SellerId,
    decimal? Price,
    [property: JsonPropertyName("currency_id")] string? CurrencyId,
    string? Condition,
    MercadoLivreShipping? Shipping)
{
    /// <summary>O guia só trabalha com produto novo e preço em reais.</summary>
    public bool IsValid => Price > 0 && CurrencyId is (null or "BRL") && Condition is (null or "new");
}

public record MercadoLivreShipping([property: JsonPropertyName("free_shipping")] bool? FreeShipping);

public record MercadoLivreUser(string? Nickname);
