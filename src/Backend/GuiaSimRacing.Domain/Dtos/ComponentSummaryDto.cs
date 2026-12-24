namespace GuiaSimRacing.Domain.Dtos;

/// <summary>Componente da listagem com as contagens calculadas no banco.</summary>
public record ComponentSummaryDto(Entities.Component Component, int ProductCount, int CompatibilityCount);
