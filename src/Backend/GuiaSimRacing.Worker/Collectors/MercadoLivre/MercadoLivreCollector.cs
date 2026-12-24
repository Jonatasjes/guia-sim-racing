using System.Net;
using GuiaSimRacing.Domain.Links;

namespace GuiaSimRacing.Worker.Collectors.MercadoLivre;

/// <summary>
/// Lê o preço pela API oficial. Funciona com links de catálogo (/p/MLB...); em anúncio avulso a API só
/// responde ao dono do anúncio, então ele continua com lançamento à mão.
/// </summary>
public class MercadoLivreCollector : IPriceCollector
{
    private readonly MercadoLivreClient _client;
    private readonly Dictionary<long, string> _sellerNames = [];

    public MercadoLivreCollector(MercadoLivreClient client)
    {
        _client = client;
    }

    public bool CanCollect(Uri url) => MercadoLivreLink.IsMercadoLivre(url);

    public async Task<CollectionResult> Collect(Uri url, CancellationToken cancellationToken)
    {
        var link = MercadoLivreLink.Parse(url);

        if (link.ProductId is null)
            return new CollectionResult.Skipped("Não é um link de catálogo (/p/MLB...). A API do Mercado Livre não mostra o preço de anúncio avulso.");

        var product = await _client.Get<MercadoLivreProduct>($"/products/{link.ProductId}", cancellationToken);

        if (product.Status == HttpStatusCode.NotFound)
            return new CollectionResult.Failed("O produto não existe mais no catálogo do Mercado Livre.");

        var offers = await _client.Get<MercadoLivreOffers>($"/products/{link.ProductId}/items", cancellationToken);
        var offer = ChooseOffer(link, product.Data, offers.Data);

        if (offer is not null)
        {
            return new CollectionResult.Collected(
                offer.Price!.Value,
                offer.Shipping?.FreeShipping == true ? 0 : null,
                await GetSellerName(offer.SellerId, cancellationToken));
        }

        if (offers.Status == HttpStatusCode.Forbidden)
            throw new CollectorUnavailableException("O Mercado Livre negou o acesso às ofertas do catálogo (403) para este aplicativo.");

        return new CollectionResult.Failed(product.Data?.ChildrenIds is { Count: > 0 }
            ? "O link é do produto genérico. Escolha a variação (cor, versão) na página e cadastre o link dela."
            : "Nenhum vendedor com oferta de produto novo no momento.");
    }

    /// <summary>
    /// A oferta escolhida no link; sem ela (ou se acabou), a que está em destaque na página; e, se a API
    /// não disser qual é, a mais barata.
    /// </summary>
    private static MercadoLivreOffer? ChooseOffer(MercadoLivreLink link, MercadoLivreProduct? product, MercadoLivreOffers? offers)
    {
        var valid = offers?.Results?.Where(offer => offer.IsValid).ToList() ?? [];

        return valid.FirstOrDefault(offer => link.ItemId is not null && offer.ItemId == link.ItemId)
            ?? (product?.BuyBoxWinner is { IsValid: true } winner ? winner : null)
            ?? valid.MinBy(offer => offer.Price);
    }

    private async Task<string> GetSellerName(long? sellerId, CancellationToken cancellationToken)
    {
        if (sellerId is not { } id)
            return "Vendedor não informado";

        if (_sellerNames.TryGetValue(id, out var known))
            return known;

        var user = await _client.Get<MercadoLivreUser>($"/users/{id}", cancellationToken);
        var name = string.IsNullOrWhiteSpace(user.Data?.Nickname) ? $"Vendedor {id}" : user.Data.Nickname;

        return _sellerNames[id] = name;
    }
}
