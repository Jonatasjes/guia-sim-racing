namespace GuiaSimRacing.Communication.Enums;

public enum SellerType
{
    /// <summary>Loja própria: só vende produto dela.</summary>
    Store = 0,

    /// <summary>Site que aceita outros vendedores, mesmo que também venda (ex.: Mercado Livre, Amazon, KaBuM).</summary>
    Marketplace = 1
}
