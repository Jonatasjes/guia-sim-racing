namespace GuiaSimRacing.Domain.Entities;

public class SetupProduct
{
    public Guid SetupId { get; set; }
    public Setup Setup { get; set; } = null!;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    /// <summary>
    /// Outra opção para uma peça ou algo para comprar depois. Não entra no total nem no que o setup precisa ter.
    /// </summary>
    public bool IsOptional { get; set; }

    /// <summary>Quando o opcional vale a pena (ex.: "Outra opção de cockpit, mais firme").</summary>
    public string? Note { get; set; }

    /// <summary>Posição do produto no setup, começando em 0. Os opcionais vêm depois dos outros.</summary>
    public short DisplayOrder { get; set; }
}
