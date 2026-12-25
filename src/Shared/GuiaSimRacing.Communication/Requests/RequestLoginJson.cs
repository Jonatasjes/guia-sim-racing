using GuiaSimRacing.Communication.Converters;
using System.Text.Json.Serialization;

namespace GuiaSimRacing.Communication.Requests;

public class RequestLoginJson
{
    public string Email { get; set; } = string.Empty;

    [JsonConverter(typeof(RawStringConverter))]
    public string Password { get; set; } = string.Empty;
}
