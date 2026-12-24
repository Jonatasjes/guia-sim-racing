namespace GuiaSimRacing.Application.UseCases;

internal static class HttpUrlRules
{
    /// <summary>Link absoluto http/https, dentro do limite de caracteres.</summary>
    public static bool IsValid(string? url, int maxLength)
    {
        return url?.Length <= maxLength
            && Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
