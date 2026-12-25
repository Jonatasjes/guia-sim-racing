namespace GuiaSimRacing.Domain.Security;

public record AccessToken(string Value, DateTime ExpiresAt);
