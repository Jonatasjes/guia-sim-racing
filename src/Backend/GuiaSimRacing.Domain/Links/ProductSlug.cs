namespace GuiaSimRacing.Domain.Links;

/// <summary>
/// Endereço do produto no site, criado uma vez a partir do nome. Não muda quando o nome muda, para não
/// quebrar links já divulgados nem o que o Google já conhece.
/// </summary>
public static class ProductSlug
{
    /// <summary>Tamanho da coluna: o slug do nome (até 150), o do SKU (até 60) e folga para o número.</summary>
    public const int MAX_LENGTH = 220;

    /// <param name="taken">Slugs já usados. O escolhido é acrescentado aqui.</param>
    public static string Create(string name, string sku, ISet<string> taken)
    {
        // Nomes iguais são raros; quando acontece, o SKU diferencia e ainda diz alguma coisa.
        var parts = new[] { Slug.From(name), Slug.From(sku) }.Where(part => part.Length > 0).ToList();
        var candidate = parts.FirstOrDefault() ?? "produto";

        if (taken.Add(candidate))
            return candidate;

        var withSku = string.Join('-', parts);

        if (taken.Add(withSku))
            return withSku;

        for (var number = 2; ; number++)
        {
            if (taken.Add($"{withSku}-{number}"))
                return $"{withSku}-{number}";
        }
    }
}
