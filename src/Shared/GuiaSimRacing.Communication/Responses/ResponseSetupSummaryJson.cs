using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseSetupSummaryJson
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public SetupStatus Status { get; set; }
    public List<Platform> Platforms { get; set; } = [];

    /// <summary>
    /// true: um produto foi excluído ou desativado depois de o setup ser salvo e, mesmo publicado, ele não
    /// aparece no site até ser corrigido.
    /// </summary>
    public bool IsPending { get; set; }

    /// <summary>
    /// Soma do melhor preço à vista de cada produto, sem o frete e sem os opcionais. Null se algum está sem preço atual: um total
    /// parcial pareceria mais barato do que é.
    /// </summary>
    public decimal? TotalPrice { get; set; }

    /// <summary>Última vez que o setup foi salvo, em UTC.</summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>Produtos do setup, na ordem de exibição, cada um com o melhor preço.</summary>
    public List<ResponseProductCardJson> Products { get; set; } = [];

    /// <summary>Produtos opcionais, na ordem de exibição. Não entram no total.</summary>
    public List<ResponseSetupOptionJson> Options { get; set; } = [];

    /// <summary>O que vale conferir no setup. Só para o admin; para o site vem sempre vazia.</summary>
    public List<ResponseSetupIssueJson> Issues { get; set; } = [];
}
