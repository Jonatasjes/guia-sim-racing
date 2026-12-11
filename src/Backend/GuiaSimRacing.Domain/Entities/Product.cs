using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

public class Product : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public ProductTier Tier { get; set; }
    public string? ReviewContent { get; set; }
    public string? YoutubeUrl { get; set; }
    public string? ImageUrl { get; set; }
    public ICollection<Category> Categories { get; set; } = [];
}
