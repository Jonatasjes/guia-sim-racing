using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

/// <summary>Componente com os produtos em que ele aparece (avulso ou em kits).</summary>
public class ResponseComponentDetailJson : ResponseComponentJson
{
    /// <summary>Produtos que contêm o componente, em ordem alfabética.</summary>
    public List<ResponseComponentProductJson> Products { get; set; } = [];
}

public class ResponseComponentProductJson
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ProductType ProductType { get; set; }
    public CatalogStatus Status { get; set; }

    /// <summary>Quantas unidades do componente vêm nesse produto.</summary>
    public short Quantity { get; set; }

    /// <summary>Imagem principal do produto (as próprias ou as dos componentes). Null se não tiver.</summary>
    public string? ImageUrl { get; set; }
}
