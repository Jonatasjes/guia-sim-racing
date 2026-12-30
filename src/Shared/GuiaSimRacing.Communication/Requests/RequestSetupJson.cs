using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Requests;

public class RequestSetupJson
{
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Endereço do setup no site, só com letras minúsculas sem acento, números e hífens. Vazio: ao criar, é
    /// gerado a partir do título; ao editar, o atual é mantido.
    /// </summary>
    public string? Slug { get; set; }

    /// <summary>Uma ou duas frases para o card do setup.</summary>
    public string? Summary { get; set; }

    /// <summary>Por que estes produtos, em HTML, como sai do editor do admin. O site limpa antes de exibir.</summary>
    public string? Content { get; set; }

    /// <summary>Sem valor, o setup fica como rascunho.</summary>
    public SetupStatus Status { get; set; }

    /// <summary>Onde o conjunto funciona. Pelo menos uma para publicar.</summary>
    public List<Platform> Platforms { get; set; } = [];

    /// <summary>Produtos do setup, na ordem de exibição. Pelo menos 1 (um kit completo já é um setup), sem repetir.</summary>
    public List<Guid> ProductIds { get; set; } = [];

    /// <summary>
    /// Outras opções ou itens para comprar depois, na ordem de exibição. Não entram no total. Um produto não pode
    /// estar aqui e em productIds.
    /// </summary>
    public List<RequestSetupOptionJson> Options { get; set; } = [];
}
