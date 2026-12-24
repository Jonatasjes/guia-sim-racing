using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Dtos;

public record CatalogSummaryDto
{
    public int TotalProducts { get; init; }
    public int TotalComponents { get; init; }
    public int TotalCompatibilities { get; init; }

    /// <summary>Produtos sem imagem própria e sem imagem em nenhum componente.</summary>
    public int ProductsWithoutImages { get; init; }

    public Dictionary<ProductType, int> ProductsByType { get; init; } = new();

    /// <summary>Marcas com a quantidade de produtos, da maior para a menor.</summary>
    public List<(string Brand, int Count)> ProductsByBrand { get; init; } = [];

    /// <summary>Data (UTC) da última importação salva. Null se nunca houve importação.</summary>
    public DateTime? LastImportAt { get; init; }
}
