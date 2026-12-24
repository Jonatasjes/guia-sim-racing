namespace GuiaSimRacing.Domain.Entities;

public class ComparisonProduct
{
    public Guid ComparisonId { get; set; }
    public Comparison Comparison { get; set; } = null!;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    /// <summary>Posição do produto na comparação, começando em 0.</summary>
    public short DisplayOrder { get; set; }
}
