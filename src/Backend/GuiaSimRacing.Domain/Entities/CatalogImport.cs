namespace GuiaSimRacing.Domain.Entities;

/// <summary>Registro de uma importação da planilha que terminou com sucesso.</summary>
public class CatalogImport : EntityBase
{
    /// <summary>Quando a importação foi salva, em UTC.</summary>
    public DateTime ImportedAt { get; set; }
}
