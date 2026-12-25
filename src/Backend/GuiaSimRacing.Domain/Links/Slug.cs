using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace GuiaSimRacing.Domain.Links;

/// <summary>Regras do endereço das páginas do site (comparação e produto).</summary>
public static partial class Slug
{
    public const int MAX_LENGTH = 150;

    public static bool IsValid(string slug) => SlugPattern().IsMatch(slug);

    /// <summary>
    /// Transforma o texto em slug: "Moza R5 × R9: qual é melhor?" vira "moza-r5-r9-qual-e-melhor".
    /// Devolve vazio se o texto não tiver nenhuma letra ou número aproveitável.
    /// </summary>
    public static string From(string text)
    {
        // Separa a letra do acento (é = e + ´) para descartar só o acento.
        var withoutAccents = new StringBuilder();

        foreach (var character in text.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                withoutAccents.Append(character);
        }

        var slug = NotAllowed().Replace(withoutAccents.ToString().ToLowerInvariant(), "-").Trim('-');

        return slug.Length <= MAX_LENGTH ? slug : slug[..MAX_LENGTH].TrimEnd('-');
    }

    [GeneratedRegex(@"^[a-z0-9]+(-[a-z0-9]+)*\z")]
    private static partial Regex SlugPattern();

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NotAllowed();
}
