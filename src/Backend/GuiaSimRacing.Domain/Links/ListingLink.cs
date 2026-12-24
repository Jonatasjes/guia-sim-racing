namespace GuiaSimRacing.Domain.Links;

/// <summary>
/// Link de anúncio sem o que muda conforme o caminho feito até a página, para reconhecer o mesmo anúncio
/// em dois endereços diferentes.
/// </summary>
public class ListingLink
{
    /// <summary>Parâmetros de rastreamento. O resto do link fica, porque pode indicar a cor ou a versão.</summary>
    private static readonly HashSet<string> TRACKING_PARAMETERS = new(StringComparer.OrdinalIgnoreCase)
    {
        "gclid", "gbraid", "wbraid", "gad_source", "gad_campaignid", "srsltid", "fbclid", "msclkid", "awc"
    };

    private readonly string _original;
    private readonly string _address;
    private readonly string? _catalogId;
    private readonly string? _itemId;

    /// <param name="url">Link absoluto http/https, já validado.</param>
    public ListingLink(string url)
    {
        _original = url.Trim();

        var uri = new Uri(_original);
        var page = GetHost(uri) + uri.AbsolutePath.TrimEnd('/');

        if (MercadoLivreLink.IsMercadoLivre(uri))
        {
            // Aqui os parâmetros são só de navegação: o que identifica o anúncio são os códigos.
            (_catalogId, _itemId) = MercadoLivreLink.Parse(uri);
            _address = page;
        }
        else
        {
            _address = page + GetQuery(uri) + uri.Fragment;
        }
    }

    /// <summary>Se os dois links levam, com certeza, ao mesmo anúncio.</summary>
    public bool IsSameListing(ListingLink other)
    {
        if (_original == other._original)
            return true;

        if (_itemId is not null || other._itemId is not null)
            return _itemId == other._itemId;

        // Sem o código da oferta, a página de catálogo não diz de qual vendedor é o anúncio.
        return _catalogId is null && other._catalogId is null && _address == other._address;
    }

    /// <summary>
    /// Se são a mesma página de catálogo e falta em pelo menos um dos links o código da oferta. Pode ser o
    /// mesmo anúncio ou o de outro vendedor.
    /// </summary>
    public bool IsSameCatalogPage(ListingLink other) =>
        _catalogId is not null && _catalogId == other._catalogId && (_itemId is null || other._itemId is null);

    /// <summary>O site do link, sem o www.</summary>
    private static string GetHost(Uri uri)
    {
        var host = uri.Host.ToLowerInvariant();

        return host.StartsWith("www.", StringComparison.Ordinal) ? host[4..] : host;
    }

    private static string GetQuery(Uri uri)
    {
        var parameters = uri.Query.TrimStart('?')
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Where(parameter => IsTracking(parameter.Split('=')[0]) == false)
            .Order(StringComparer.Ordinal)
            .ToList();

        return parameters.Count == 0 ? string.Empty : $"?{string.Join('&', parameters)}";
    }

    private static bool IsTracking(string name) =>
        name.StartsWith("utm_", StringComparison.OrdinalIgnoreCase) || TRACKING_PARAMETERS.Contains(name);
}
