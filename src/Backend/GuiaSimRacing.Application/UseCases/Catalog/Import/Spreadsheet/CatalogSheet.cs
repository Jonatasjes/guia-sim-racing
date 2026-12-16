using ClosedXML.Excel;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Catalog.Import.Spreadsheet;

/// <summary>
/// Uma aba da planilha, com o mapa de colunas pelo nome do cabeçalho (linha 1).
/// Os erros encontrados na leitura vão para a lista compartilhada da importação.
/// </summary>
internal sealed class CatalogSheet
{
    private readonly IXLWorksheet _worksheet;
    private readonly Dictionary<string, int> _columns;

    private CatalogSheet(string name, IXLWorksheet worksheet, Dictionary<string, int> columns, List<string> errors)
    {
        Name = name;
        _worksheet = worksheet;
        _columns = columns;
        Errors = errors;
    }

    public string Name { get; }
    public List<string> Errors { get; }

    /// <summary>
    /// Abre a aba e confere se as colunas obrigatórias existem.
    /// Retorna null (e registra o erro) quando a aba ou alguma coluna obrigatória falta.
    /// </summary>
    public static CatalogSheet? Open(XLWorkbook workbook, string name, IEnumerable<string> requiredColumns, List<string> errors)
    {
        if (workbook.TryGetWorksheet(name, out var worksheet) == false)
        {
            errors.Add(string.Format(ResourceMessagesException.CATALOG_SHEET_MISSING, name));
            return null;
        }

        var columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var cell in worksheet.Row(1).CellsUsed())
        {
            var header = cell.GetString().Trim();

            if (header.Length > 0)
                columns.TryAdd(header, cell.Address.ColumnNumber);
        }

        var missing = requiredColumns.Where(column => columns.ContainsKey(column) == false).ToList();

        foreach (var column in missing)
            errors.Add(string.Format(ResourceMessagesException.CATALOG_COLUMN_MISSING, name, column));

        return missing.Count > 0 ? null : new CatalogSheet(name, worksheet, columns, errors);
    }

    public bool HasColumn(string column) => _columns.ContainsKey(column);

    /// <summary>Linhas com algum valor preenchido, a partir da linha 2.</summary>
    public IEnumerable<CatalogRow> Rows()
    {
        var lastRow = _worksheet.LastRowUsed()?.RowNumber() ?? 1;

        for (var number = 2; number <= lastRow; number++)
        {
            var row = _worksheet.Row(number);

            if (_columns.Values.All(column => row.Cell(column).Value.IsBlank))
                continue;

            yield return new CatalogRow(this, row);
        }
    }

    internal IXLCell? Cell(IXLRow row, string column)
    {
        return _columns.TryGetValue(column, out var number) ? row.Cell(number) : null;
    }
}
