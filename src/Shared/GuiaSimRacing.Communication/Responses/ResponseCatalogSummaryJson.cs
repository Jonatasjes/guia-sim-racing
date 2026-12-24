using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseCatalogSummaryJson
{
    public int TotalProducts { get; set; }
    public int TotalComponents { get; set; }
    public int TotalCompatibilities { get; set; }

    /// <summary>Produtos sem imagem própria e sem imagem em nenhum componente.</summary>
    public int ProductsWithoutImages { get; set; }

    /// <summary>Todos os tipos de produto, inclusive os que têm zero.</summary>
    public List<ResponseProductTypeCountJson> ProductsByType { get; set; } = [];

    /// <summary>Marcas da que tem mais produtos para a que tem menos.</summary>
    public List<ResponseBrandCountJson> ProductsByBrand { get; set; } = [];

    /// <summary>Data (UTC) da última importação salva. Null se nunca houve importação.</summary>
    public DateTime? LastImportAt { get; set; }
}

public class ResponseProductTypeCountJson
{
    public ProductType ProductType { get; set; }
    public int Count { get; set; }
}

public class ResponseBrandCountJson
{
    public string Brand { get; set; } = string.Empty;
    public int Count { get; set; }
}
