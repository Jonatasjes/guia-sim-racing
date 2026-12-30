namespace GuiaSimRacing.Communication.Enums;

/// <summary>Ponto a conferir num setup. Não impede a publicação.</summary>
public enum SetupIssueType
{
    /// <summary>Nenhum produto do setup traz esse tipo de peça (base, volante ou pedais).</summary>
    MissingPart = 0,

    /// <summary>O produto não tem preço atual, então o setup fica sem total.</summary>
    NoPrice = 1,

    /// <summary>Não há compatibilidade cadastrada entre a peça e o resto do setup.</summary>
    NotCompatible = 2,

    /// <summary>Só funciona com uma peça que não está no setup (ex.: um adaptador).</summary>
    MissingRequired = 3,

    /// <summary>O produto ou a ligação não vale para alguma plataforma do setup.</summary>
    PlatformNotSupported = 4
}
