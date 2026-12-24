using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

/// <summary>Componente na listagem.</summary>
public class ResponseComponentSummaryJson
{
    public Guid Id { get; set; }

    /// <summary>Id do produto avulso desse componente, quando ele também é vendido sozinho.</summary>
    public Guid? ProductId { get; set; }

    public string Sku { get; set; } = string.Empty;
    public ComponentType ComponentType { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Series { get; set; }
    public CatalogStatus Status { get; set; }

    /// <summary>Imagem principal da peça. Null se ela não tem imagem.</summary>
    public string? MainImageUrl { get; set; }

    public int ImageCount { get; set; }

    /// <summary>Em quantos produtos (avulsos e kits) a peça aparece.</summary>
    public int ProductCount { get; set; }

    /// <summary>Em quantas compatibilidades a peça aparece, como origem ou destino.</summary>
    public int CompatibilityCount { get; set; }
}
