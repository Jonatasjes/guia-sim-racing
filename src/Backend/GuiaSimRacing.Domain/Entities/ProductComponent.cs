namespace GuiaSimRacing.Domain.Entities;

public class ProductComponent
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public Guid ComponentId { get; set; }
    public Component Component { get; set; } = null!;
    public short Quantity { get; set; } = 1;
}
