using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Dtos;

public record ComponentFilterDto
{
    /// <summary>Trecho do SKU, da marca, do modelo ou da série.</summary>
    public string? Search { get; init; }

    public ComponentType? ComponentType { get; init; }

    public bool? HasImages { get; init; }

    /// <summary>true: só peças que aparecem apenas em kits. false: só as vendidas sozinhas.</summary>
    public bool? OnlyInKits { get; init; }
}
