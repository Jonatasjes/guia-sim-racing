namespace GuiaSimRacing.Application.UseCases.Images;

/// <summary>
/// Formato aceito para links de imagem, igual no endpoint de imagens e na importação da planilha.
/// </summary>
internal static class ImageUrlRules
{
    /// <summary>
    /// Aceita um link absoluto http/https ("https://cdn.exemplo.com/foto.webp") ou um caminho
    /// a partir da raiz do site ("/GTX2-BLK300BLK-img-01.png"), para imagens hospedadas no
    /// próprio projeto. Recusa caminhos sem a barra inicial, links que começam com "//",
    /// barras invertidas e espaços.
    /// </summary>
    public static bool IsValid(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return false;

        // O caminho relativo vem antes: no Linux, o .NET lê "/foto.png" como URI absoluta file://.
        if (IsRootRelativePath(url))
            return true;

        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }

    private static bool IsRootRelativePath(string url)
    {
        return url.StartsWith('/')
            && url.StartsWith("//") == false
            && url.Contains('\\') == false
            && url.Any(char.IsWhiteSpace) == false
            && Uri.IsWellFormedUriString(url, UriKind.Relative);
    }
}
