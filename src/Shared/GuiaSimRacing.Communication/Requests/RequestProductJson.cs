using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Requests;

public class RequestProductJson
{
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public ProductTier Tier { get; set; }
    public string? ReviewContent { get; set; }
    public string? YoutubeUrl { get; set; }
    public string? ImageUrl { get; set; }
    public List<Guid> CategoryIds { get; set; } = [];
}
