using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Dtos;

public record ComponentFilterDto
{
    /// <summary>Trecho do SKU, da marca, do modelo ou da série.</summary>
    public string? Search { get; init; }

    public ComponentType? ComponentType { get; init; }
}
