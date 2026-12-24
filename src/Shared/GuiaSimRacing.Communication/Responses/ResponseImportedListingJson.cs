using GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Communication.Responses;

public class ResponseImportedListingJson
{
    /// <summary>Número da linha na planilha, como veio na requisição.</summary>
    public int Line { get; set; }
    public ImportedListingStatus Status { get; set; }

    /// <summary>Loja, com o nome do cadastro. Null se ela não estiver cadastrada.</summary>
    public string? SellerName { get; set; }

    /// <summary>Quem vende, como vai ficar guardado. Null em loja própria.</summary>
    public string? SoldBy { get; set; }

    /// <summary>true se o anúncio existe, mas está desativado. O preço é lançado e ele continua desativado.</summary>
    public bool IsInactive { get; set; }

    /// <summary>Por que a linha não pode ser gravada.</summary>
    public List<string> Errors { get; set; } = [];
}
