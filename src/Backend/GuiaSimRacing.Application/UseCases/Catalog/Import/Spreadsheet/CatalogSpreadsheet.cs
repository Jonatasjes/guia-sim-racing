using GuiaSimRacing.Domain.Entities;

namespace GuiaSimRacing.Application.UseCases.Catalog.Import.Spreadsheet;

/// <summary>Conteúdo da planilha já convertido, antes de ser comparado com o banco.</summary>
internal sealed class CatalogSpreadsheet
{
    public List<ComponentDraft> Components { get; } = [];
    public List<ProductDraft> Products { get; } = [];
    public List<ProductComponentDraft> ProductComponents { get; } = [];
    public List<CompatibilityDraft> Compatibilities { get; } = [];
    public List<string> Errors { get; } = [];
}

/// <param name="Entity">Componente montado com os valores da planilha (ainda sem ligação com o banco).</param>
/// <param name="HasImageColumn">Indica se a aba trouxe a coluna ImageUrls; se não trouxe, as imagens do banco são mantidas.</param>
internal sealed record ComponentDraft(string SheetName, int Row, Component Entity, string? CombinedWithSku, bool HasImageColumn);

/// <param name="HasReviewColumns">Indica se a aba trouxe as colunas de review; se não trouxe, a review do banco é mantida.</param>
/// <param name="HasImageColumn">Indica se a aba trouxe a coluna de imagens; se não trouxe, as imagens do banco são mantidas.</param>
internal sealed record ProductDraft(int Row, Product Entity, bool HasReviewColumns, bool HasImageColumn);

internal sealed record ProductComponentDraft(int Row, string ProductSku, string ComponentSku, short Quantity);

internal sealed record CompatibilityDraft(int Row, string SourceSku, string TargetSku, string? RequiredSku, Compatibility Entity);
