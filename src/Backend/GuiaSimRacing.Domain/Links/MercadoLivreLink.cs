using System.Text.RegularExpressions;

namespace GuiaSimRacing.Domain.Links;

/// <summary>Os códigos que identificam um anúncio num link do Mercado Livre.</summary>
/// <param name="ProductId">Produto do catálogo (link /p/MLB...), com as ofertas de vários vendedores.</param>
/// <param name="ItemId">Anúncio de um vendedor. Num link de catálogo, é a oferta escolhida.</param>
public partial record MercadoLivreLink(string? ProductId, string? ItemId)
{
    public static bool IsMercadoLivre(Uri url) =>
        url.Host.Equals("mercadolivre.com.br", StringComparison.OrdinalIgnoreCase) ||
        url.Host.EndsWith(".mercadolivre.com.br", StringComparison.OrdinalIgnoreCase) ||
        url.Host.Equals("mercadolivre.com", StringComparison.OrdinalIgnoreCase) ||
        url.Host.EndsWith(".mercadolivre.com", StringComparison.OrdinalIgnoreCase);

    public static MercadoLivreLink Parse(Uri url)
    {
        // Os filtros da página vêm codificados (item_id%3AMLB...), depois do ? ou do #.
        var parameters = Uri.UnescapeDataString(url.Query + url.Fragment);

        var productId = CatalogPath().Match(url.AbsolutePath);
        var itemId = ItemParameter().Match(parameters);

        if (productId.Success)
            return new MercadoLivreLink(ToId(productId), itemId.Success ? ToId(itemId) : null);

        var itemPath = ItemPath().Match(url.AbsolutePath);

        return new MercadoLivreLink(null, itemPath.Success ? ToId(itemPath) : itemId.Success ? ToId(itemId) : null);
    }

    private static string ToId(Match match) => $"MLB{match.Groups[1].Value}";

    [GeneratedRegex(@"/p/MLB(\d+)", RegexOptions.IgnoreCase)]
    private static partial Regex CatalogPath();

    [GeneratedRegex(@"^/MLB-?(\d+)", RegexOptions.IgnoreCase)]
    private static partial Regex ItemPath();

    [GeneratedRegex(@"(?:item_id[:=]|wid=)MLB(\d+)", RegexOptions.IgnoreCase)]
    private static partial Regex ItemParameter();
}
