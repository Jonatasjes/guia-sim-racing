using GuiaSimRacing.Communication.Converters;
using System.Text.Json.Serialization;

namespace GuiaSimRacing.Communication.Requests;

public class RequestChangePasswordJson
{
    [JsonConverter(typeof(RawStringConverter))]
    public string CurrentPassword { get; set; } = string.Empty;

    /// <summary>De 12 caracteres a 72 bytes, diferente da atual.</summary>
    [JsonConverter(typeof(RawStringConverter))]
    public string NewPassword { get; set; } = string.Empty;
}
