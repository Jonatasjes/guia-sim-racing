namespace GuiaSimRacing.Domain.Entities;

public class SetupProduct
{
    public Guid SetupId { get; set; }
    public Setup Setup { get; set; } = null!;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    /// <summary>Posição do produto no setup, começando em 0.</summary>
    public short DisplayOrder { get; set; }
}
