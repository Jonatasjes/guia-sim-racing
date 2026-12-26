using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

/// <summary>Comparação escrita entre dois ou mais produtos do mesmo tipo.</summary>
public class Comparison : EntityBase
{
    public const int MIN_PRODUCTS = 2;

    /// <summary>Endereço da comparação no site (ex.: r5-vs-r9). Único.</summary>
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }

    /// <summary>Texto da comparação, em HTML.</summary>
    public string? Content { get; set; }

    /// <summary>Link do vídeo da comparação no YouTube.</summary>
    public string? YoutubeUrl { get; set; }
    public ComparisonStatus Status { get; set; } = ComparisonStatus.Draft;

    /// <summary>Última vez que a comparação foi salva, em UTC.</summary>
    public DateTime UpdatedAt { get; set; }
    public ICollection<ComparisonProduct> Products { get; set; } = [];

    /// <summary>
    /// Se ainda há produtos ativos suficientes e todos do mesmo tipo. Pode deixar de valer depois de salva,
    /// quando um produto é excluído, desativado ou muda de tipo na importação. Os produtos precisam estar
    /// carregados.
    /// </summary>
    public bool HasValidProducts()
    {
        var types = Products
            .Where(comparisonProduct => comparisonProduct.Product.IsActive)
            .Select(comparisonProduct => comparisonProduct.Product.ProductType)
            .ToList();

        return types.Count >= MIN_PRODUCTS && types.Distinct().Count() == 1;
    }

    /// <summary>Deixa só o que o site pode mostrar. Para comparações lidas sem rastreamento.</summary>
    public void RemoveInactiveProducts()
    {
        Products = Products.Where(comparisonProduct => comparisonProduct.Product.IsActive).ToList();
    }
}
