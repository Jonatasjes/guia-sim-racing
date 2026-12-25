using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

/// <summary>Dados resumidos de um componente citado por outro (compatibilidade, peça combinada).</summary>
public class ResponseComponentReferenceJson
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public ComponentType ComponentType { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Series { get; set; }

    /// <summary>Imagem principal da peça. Null se ela não tem imagem.</summary>
    public string? MainImageUrl { get; set; }

    /// <summary>Id do produto avulso desse componente, quando ele também é vendido sozinho. Null se só vem em kits.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Endereço no site do produto avulso. Null quando productId é null.</summary>
    public string? ProductSlug { get; set; }
}
