using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Dtos;

public record ProductFilterDto
{
    public string? Search { get; init; }
    public List<ProductTier>? Tiers { get; init; }
    public List<Guid>? CategoryIds { get; init; }
}
