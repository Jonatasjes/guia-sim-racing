using System.Text.Json;
using System.Text.Json.Serialization;

namespace GuiaSimRacing.Communication.Converters;

/// <summary>
/// Mantém o texto como veio. O conversor padrão da API tira espaços das pontas e junta os repetidos,
/// o que mudaria uma senha sem avisar.
/// </summary>
public class RawStringConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => reader.GetString();

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) => writer.WriteStringValue(value);
}
