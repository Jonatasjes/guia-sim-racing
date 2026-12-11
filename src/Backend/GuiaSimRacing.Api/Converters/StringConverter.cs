using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace GuiaSimRacing.Api.Converters;

public partial class StringConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString()?.Trim();

        if (value is null)
            return value;

        return RemoveExtraBlankSpace().Replace(value, " ");
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }

    // Diferente do pagoufacil-admin-api, preserva quebras de linha para não
    // achatar textos longos como o ReviewContent.
    [GeneratedRegex(@"[^\S\r\n]+")]
    private static partial Regex RemoveExtraBlankSpace();
}
