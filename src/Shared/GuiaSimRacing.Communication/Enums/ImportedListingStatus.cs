namespace GuiaSimRacing.Communication.Enums;

/// <summary>O que acontece com uma linha da planilha de preços.</summary>
public enum ImportedListingStatus
{
    /// <summary>Cria o anúncio e lança o preço.</summary>
    New = 0,

    /// <summary>O anúncio já existe: só lança o preço (e troca o link de afiliado, se vier um).</summary>
    Existing = 1,

    /// <summary>Tem erro e não pode ser gravada.</summary>
    Invalid = 2
}
