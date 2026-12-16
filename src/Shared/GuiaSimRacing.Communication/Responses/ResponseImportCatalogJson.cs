namespace GuiaSimRacing.Communication.Responses;

public class ResponseImportCatalogJson
{
    public ResponseImportSummaryJson Components { get; set; } = new();
    public ResponseImportSummaryJson Products { get; set; } = new();
    public ResponseImportSummaryJson ProductComponents { get; set; } = new();
    public ResponseImportSummaryJson Compatibilities { get; set; } = new();
}

public class ResponseImportSummaryJson
{
    public int Created { get; set; }
    public int Updated { get; set; }
    public int Removed { get; set; }
}
