using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

public class Compatibility : EntityBase
{
    public Guid SourceId { get; set; }
    public Component Source { get; set; } = null!;
    public Guid TargetId { get; set; }
    public Component Target { get; set; } = null!;

    /// <summary>Componente que precisa estar presente para a ligação funcionar (ex.: a pedaleira que recebe o kit de upgrade).</summary>
    public Guid? RequiredId { get; set; }
    public Component? Required { get; set; }

    public CompatibilityType CompatibilityType { get; set; }
    public ConnectionMode ConnectionMode { get; set; }
    public Platform Platforms { get; set; }
    public string? Notes { get; set; }

    /// <summary>URL ou nome do fabricante que confirma a compatibilidade.</summary>
    public string? SourceReference { get; set; }
}
