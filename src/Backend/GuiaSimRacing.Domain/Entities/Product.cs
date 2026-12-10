namespace GuiaSimRacing.Domain.Entities;

public sealed class Product
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? Category { get; set; }
    public required string Tier { get; set; }
    public string? ReviewContent { get; set; }
    public string? YoutubeUrl { get; set; }
}
