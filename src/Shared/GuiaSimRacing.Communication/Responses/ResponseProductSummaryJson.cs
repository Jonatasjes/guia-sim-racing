using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseProductSummaryJson
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    /// <summary>Endereço do produto no site (ex.: base-moza-r5).</summary>
    public string Slug { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Series { get; set; }
    public CatalogStatus Status { get; set; }

    /// <summary>false: desativado no admin, não aparece no site.</summary>
    public bool IsActive { get; set; }
    public ProductType ProductType { get; set; }
    public List<Platform> Platforms { get; set; } = [];
    public TargetLevel? TargetLevel { get; set; }

    /// <summary>Imagem principal do produto (a própria ou, se não tiver, a dos componentes). Null se não houver nenhuma.</summary>
    public string? ImageUrl { get; set; }
}
