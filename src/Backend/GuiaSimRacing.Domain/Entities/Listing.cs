namespace GuiaSimRacing.Domain.Entities;

/// <summary>Anúncio de um produto novo (não usado) numa loja. É fixo; os preços se acumulam nele.</summary>
public class Listing : EntityBase
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public Guid SellerId { get; set; }
    public Seller Seller { get; set; } = null!;
    public string Url { get; set; } = string.Empty;

    /// <summary>Código do produto na loja.</summary>
    public string? SellerProductCode { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Data (UTC) da última coleta que deu erro. Só vale enquanto for mais nova que o último preço:
    /// uma coleta que dá certo depois já resolve o erro.
    /// </summary>
    public DateTime? LastErrorAt { get; set; }
    public string? LastError { get; set; }
    public ICollection<PriceSnapshot> Prices { get; set; } = [];
}
