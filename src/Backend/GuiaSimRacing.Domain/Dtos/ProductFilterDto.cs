using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Dtos;

public record ProductFilterDto
{
    /// <summary>Só estes produtos. Null não restringe; lista vazia não traz nenhum.</summary>
    public List<Guid>? Ids { get; init; }

    /// <summary>Todos menos estes produtos.</summary>
    public List<Guid>? ExcludedIds { get; init; }

    /// <summary>Estes produtos vêm antes dos outros. Não restringe o resultado, só muda a ordem.</summary>
    public List<Guid>? FirstIds { get; init; }

    public string? Search { get; init; }
    public List<ProductType>? ProductTypes { get; init; }

    /// <summary>Marcas já em minúsculas.</summary>
    public List<string>? Brands { get; init; }

    /// <summary>Plataformas juntas num valor só; o produto precisa ter pelo menos uma delas.</summary>
    public Platform? Platforms { get; init; }

    public List<TargetLevel>? TargetLevels { get; init; }
    public List<CatalogStatus>? Statuses { get; init; }
    public Guid? CompatibleWithProductId { get; init; }
    public decimal? MinPeakTorqueNm { get; init; }
    public decimal? MaxPeakTorqueNm { get; init; }
    public decimal? MinLoadCellCapacityKg { get; init; }
    public decimal? MaxLoadCellCapacityKg { get; init; }
    public bool? HasImages { get; init; }
    public bool? HasReview { get; init; }
    public bool? HasTargetLevel { get; init; }
    public bool? IsActive { get; init; }
}
