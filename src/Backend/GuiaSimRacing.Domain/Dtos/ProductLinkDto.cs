namespace GuiaSimRacing.Domain.Dtos;

/// <summary>O necessário para linkar a página de um produto: o id no admin e o slug no site.</summary>
public record ProductLinkDto(Guid Id, string Slug);
