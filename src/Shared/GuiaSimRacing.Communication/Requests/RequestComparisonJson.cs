using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Requests;

public class RequestComparisonJson
{
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Endereço da comparação no site, só com letras minúsculas sem acento, números e hífens (ex.: r5-vs-r9).
    /// Vazio: ao criar, é gerado a partir do título; ao editar, o atual é mantido.
    /// </summary>
    public string? Slug { get; set; }

    /// <summary>Texto curto para o card da comparação na página do produto.</summary>
    public string? Summary { get; set; }

    /// <summary>
    /// Texto da comparação em HTML (títulos, negrito, listas...), como sai do editor do admin.
    /// Obrigatório para publicar. O site limpa o HTML antes de exibir.
    /// </summary>
    public string? Content { get; set; }

    /// <summary>Link do vídeo da comparação no YouTube (youtube.com ou youtu.be). Vazio ou null: sem vídeo.</summary>
    public string? YoutubeUrl { get; set; }

    /// <summary>Sem valor, a comparação fica como rascunho.</summary>
    public ComparisonStatus Status { get; set; }

    /// <summary>Produtos comparados, na ordem de exibição. Pelo menos 2, sem repetir e todos do mesmo tipo.</summary>
    public List<Guid> ProductIds { get; set; } = [];
}
