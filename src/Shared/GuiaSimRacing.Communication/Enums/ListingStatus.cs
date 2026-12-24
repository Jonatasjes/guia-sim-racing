namespace GuiaSimRacing.Communication.Enums;

/// <summary>Situação do anúncio, calculada na consulta. Vale a primeira que se aplicar, de baixo para cima.</summary>
public enum ListingStatus
{
    /// <summary>Atual: preço recente, em estoque e sem suspeita.</summary>
    Current = 0,

    /// <summary>Preço muito abaixo dos outros anúncios do produto, ainda não conferido.</summary>
    Suspicious = 1,

    OutOfStock = 2,

    /// <summary>Sem coleta há mais de 7 dias ou com erro na última coleta.</summary>
    Outdated = 3,

    /// <summary>Anúncio cadastrado que ainda não recebeu nenhum preço.</summary>
    NoPrice = 4,

    /// <summary>O anúncio ou a loja está desativado.</summary>
    Inactive = 5
}
