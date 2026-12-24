using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

public class Product : EntityBase
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Series { get; set; }
    public CatalogStatus Status { get; set; } = CatalogStatus.Active;

    /// <summary>
    /// false esconde o produto do site, sem apagar nada. Só muda pelo admin; a importação não altera.
    /// Não confundir com <see cref="Status"/>, que diz se o produto saiu de linha.
    /// </summary>
    public bool IsActive { get; set; } = true;
    public ProductType ProductType { get; set; }
    public Platform Platforms { get; set; }
    public string? Url { get; set; }
    /// <summary>
    /// Imagens próprias do produto (ex.: foto do kit montado), na ordem de exibição. Opcional:
    /// sem imagens próprias, o produto usa as dos componentes.
    /// </summary>
    public List<string> ImageUrls { get; set; } = [];
    public decimal? WeightKg { get; set; }
    public ConnectionType Connection { get; set; }
    public TargetLevel? TargetLevel { get; set; }
    public string? LevelNotes { get; set; }
    public string? Notes { get; set; }
    public string? ReviewContent { get; set; }
    public string? YoutubeUrl { get; set; }
    public ICollection<ProductComponent> Components { get; set; } = [];
}
