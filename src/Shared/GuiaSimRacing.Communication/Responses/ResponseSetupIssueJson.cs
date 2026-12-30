using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

/// <summary>Ponto a conferir num setup.</summary>
public class ResponseSetupIssueJson
{
    public SetupIssueType Type { get; set; }

    /// <summary>Produto com o problema. Null quando falta uma peça.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>A peça que falta (MissingPart) ou a peça do produto que não se liga ao resto.</summary>
    public ComponentType? ComponentType { get; set; }

    /// <summary>Nome da peça obrigatória que não está no setup (MissingRequired).</summary>
    public string? RequiredName { get; set; }

    /// <summary>Plataformas do setup em que não funciona (PlatformNotSupported).</summary>
    public List<Platform> Platforms { get; set; } = [];
}
