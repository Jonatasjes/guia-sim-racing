using ClosedXML.Excel;
using GuiaSimRacing.Exceptions;
using System.Globalization;

namespace GuiaSimRacing.Application.UseCases.Catalog.Import.Spreadsheet;

/// <summary>
/// Uma linha de uma aba. Cada leitura converte o valor da célula e, se ele for inválido
/// ou faltar, registra o erro com a aba, a linha e o campo e devolve um valor padrão.
/// </summary>
internal sealed class CatalogRow
{
    private static readonly CultureInfo BrazilianCulture = CultureInfo.GetCultureInfo("pt-BR");

    private readonly CatalogSheet _sheet;
    private readonly IXLRow _row;

    public CatalogRow(CatalogSheet sheet, IXLRow row)
    {
        _sheet = sheet;
        _row = row;
    }

    public string SheetName => _sheet.Name;
    public int Number => _row.RowNumber();

    public string RequiredText(string column, int maxLength)
    {
        var text = OptionalText(column, maxLength);

        if (text is null)
            AddRequiredError(column);

        return text ?? string.Empty;
    }

    public string? OptionalText(string column, int? maxLength = null)
    {
        var text = ReadText(column);

        if (text is not null && maxLength is not null && text.Length > maxLength)
            AddError(ResourceMessagesException.CATALOG_FIELD_MAX_LENGTH, column, maxLength.Value);

        return text;
    }

    public decimal RequiredPositiveDecimal(string column)
    {
        var value = OptionalPositiveDecimal(column);

        if (value is null && ReadText(column) is null)
            AddRequiredError(column);

        return value ?? 0;
    }

    public decimal? OptionalPositiveDecimal(string column)
    {
        var value = OptionalDecimal(column);

        if (value is <= 0)
        {
            AddError(ResourceMessagesException.CATALOG_FIELD_MUST_BE_POSITIVE, column);
            return null;
        }

        return value;
    }

    public decimal? OptionalDecimal(string column)
    {
        var cell = _sheet.Cell(_row, column);

        if (cell is null || cell.Value.IsBlank)
            return null;

        if (cell.Value.IsNumber)
            return (decimal)cell.Value.GetNumber();

        var text = cell.GetString().Trim();

        if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ||
            decimal.TryParse(text, NumberStyles.Number, BrazilianCulture, out value))
            return value;

        AddInvalidError(column, text);
        return null;
    }

    public short? OptionalShort(string column)
    {
        var value = OptionalDecimal(column);

        if (value is null)
            return null;

        if (value < 0 || value > short.MaxValue || value != decimal.Truncate(value.Value))
        {
            AddInvalidError(column, value.Value.ToString(CultureInfo.InvariantCulture));
            return null;
        }

        return (short)value.Value;
    }

    public bool RequiredBool(string column)
    {
        var value = OptionalBool(column);

        if (value is null && ReadText(column) is null)
            AddRequiredError(column);

        return value ?? false;
    }

    public bool? OptionalBool(string column)
    {
        var cell = _sheet.Cell(_row, column);

        if (cell is null || cell.Value.IsBlank)
            return null;

        if (cell.Value.IsBoolean)
            return cell.Value.GetBoolean();

        var text = cell.GetString().Trim();

        switch (text.ToLowerInvariant())
        {
            case "true" or "verdadeiro" or "sim" or "yes" or "1":
                return true;
            case "false" or "falso" or "não" or "nao" or "no" or "0":
                return false;
            default:
                AddInvalidError(column, text);
                return null;
        }
    }

    public TEnum RequiredEnum<TEnum>(string column) where TEnum : struct, Enum
    {
        var value = OptionalEnum<TEnum>(column);

        if (value is null && ReadText(column) is null)
            AddRequiredError(column);

        return value ?? default;
    }

    public TEnum? OptionalEnum<TEnum>(string column) where TEnum : struct, Enum
    {
        var text = ReadText(column);

        if (text is null)
            return null;

        if (CatalogValueParser.TryParse<TEnum>(text, out var value))
            return value;

        AddInvalidError(column, text);
        return null;
    }

    /// <summary>Lê uma lista de valores (ex.: "PC, PS4, PS5"). Célula vazia vira None.</summary>
    public TEnum Flags<TEnum>(string column) where TEnum : struct, Enum
    {
        var text = ReadText(column);

        if (text is null)
            return default;

        if (CatalogValueParser.TryParseFlags<TEnum>(text, out var value, out var invalidItem))
            return value;

        AddInvalidError(column, invalidItem ?? text);
        return default;
    }

    /// <summary>
    /// Lê uma lista de URLs separadas por ";", mantendo a ordem e ignorando repetidas.
    /// Cada URL precisa ser HTTP ou HTTPS e respeitar o tamanho máximo.
    /// </summary>
    public List<string> UrlList(string column, int itemMaxLength)
    {
        var text = ReadText(column);

        if (text is null)
            return [];

        var urls = new List<string>();

        foreach (var item in text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (item.Length > itemMaxLength)
            {
                AddError(ResourceMessagesException.CATALOG_FIELD_MAX_LENGTH, column, itemMaxLength);
                continue;
            }

            var isHttpUrl = Uri.TryCreate(item, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

            if (isHttpUrl == false)
            {
                AddInvalidError(column, item);
                continue;
            }

            if (urls.Contains(item) == false)
                urls.Add(item);
        }

        return urls;
    }

    public void AddError(string messageFormat, params object[] extraArguments)
    {
        object[] arguments = [SheetName, Number, .. extraArguments];

        _sheet.Errors.Add(string.Format(messageFormat, arguments));
    }

    private void AddRequiredError(string column) => AddError(ResourceMessagesException.CATALOG_FIELD_REQUIRED, column);

    private void AddInvalidError(string column, string value) => AddError(ResourceMessagesException.CATALOG_FIELD_INVALID, value, column);

    private string? ReadText(string column)
    {
        var cell = _sheet.Cell(_row, column);

        if (cell is null || cell.Value.IsBlank)
            return null;

        var text = cell.Value.IsNumber
            ? cell.Value.GetNumber().ToString(CultureInfo.InvariantCulture)
            : cell.GetString().Trim();

        return text.Length == 0 ? null : text;
    }
}
