using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

public abstract class Component : EntityBase
{
    protected Component(ComponentType componentType)
    {
        ComponentType = componentType;
    }

    public string Sku { get; set; } = string.Empty;
    public ComponentType ComponentType { get; private set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Series { get; set; }
    public CatalogStatus Status { get; set; } = CatalogStatus.Active;
    public decimal? WeightKg { get; set; }
    public ConnectionType Connection { get; set; }
    public string? Notes { get; set; }

    /// <summary>Links das imagens da peça, na ordem de exibição. A primeira é a imagem principal.</summary>
    public List<string> ImageUrls { get; set; } = [];
}
