namespace GuiaSimRacing.Communication.Requests;

/// <summary>Linhas da planilha de preços de um produto.</summary>
public class RequestImportListingsJson
{
    /// <summary>true só confere e devolve o que aconteceria, sem gravar nada.</summary>
    public required bool DryRun { get; set; }

    public List<RequestImportListingJson> Rows { get; set; } = [];
}

public class RequestImportListingJson
{
    /// <summary>Número da linha na planilha, para as mensagens.</summary>
    public int Line { get; set; }

    /// <summary>Nome da loja, como está cadastrada (sem diferenciar maiúsculas). Ela precisa já existir.</summary>
    public string Store { get; set; } = string.Empty;

    /// <summary>Página do produto na loja. É por ela que se descobre se o anúncio já existe.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>Sem valor, o anúncio que já existe mantém o link de afiliado que tem.</summary>
    public string? AffiliateUrl { get; set; }

    /// <summary>Quem vende, obrigatório em marketplace. Em loja própria é ignorado.</summary>
    public string? SoldBy { get; set; }

    /// <summary>Preço à vista (PIX ou boleto).</summary>
    public decimal CashPrice { get; set; }

    /// <summary>Valor total parcelado. Se vier, installmentCount também é obrigatório.</summary>
    public decimal? InstallmentPrice { get; set; }

    public short? InstallmentCount { get; set; }
}
