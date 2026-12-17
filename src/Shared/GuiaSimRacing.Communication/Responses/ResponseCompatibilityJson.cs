using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseCompatibilityJson
{
    public Guid Id { get; set; }
    public CompatibilityType CompatibilityType { get; set; }
    public ConnectionMode ConnectionMode { get; set; }
    public ResponseComponentReferenceJson Source { get; set; } = new();
    public ResponseComponentReferenceJson Target { get; set; } = new();

    /// <summary>Componente que precisa estar presente para a ligação funcionar.</summary>
    public ResponseComponentReferenceJson? Required { get; set; }

    public List<Platform> Platforms { get; set; } = [];
    public string? Notes { get; set; }

    /// <summary>URL ou nome do fabricante que confirma a compatibilidade.</summary>
    public string? SourceReference { get; set; }
}
