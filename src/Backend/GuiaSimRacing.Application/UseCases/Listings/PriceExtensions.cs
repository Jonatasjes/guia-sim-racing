using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Application.UseCases.Listings;

/// <summary>Regras de lançamento de preço, iguais para um preço só e para a planilha.</summary>
internal static class PriceExtensions
{
    /// <summary>
    /// O nome de quem vende como deve ser guardado, ou null se ele faltar num marketplace ou se for loja
    /// própria (quem vende é a loja). Um nome já usado mantém a mesma grafia, para "loja xyz" e "Loja XYZ"
    /// não virarem dois vendedores.
    /// </summary>
    /// <param name="known">Vendedores já usados na loja e em quantos preços cada um aparece.</param>
    public static string? GetSoldBy(this Seller seller, string? soldBy, Dictionary<string, int> known)
    {
        if (seller.Type != SellerType.Marketplace || string.IsNullOrWhiteSpace(soldBy))
            return null;

        var name = soldBy.Trim();

        if (string.Equals(name, seller.Name, StringComparison.OrdinalIgnoreCase))
            return seller.Name;

        return known
            .Where(pair => string.Equals(pair.Key, name, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(pair => pair.Value)
            .Select(pair => pair.Key)
            .FirstOrDefault() ?? name;
    }

    /// <param name="soldBy">Vendedor já conferido por <see cref="GetSoldBy"/>.</param>
    /// <param name="latest">Preço mais recente do anúncio, se houver.</param>
    public static PriceSnapshot ToSnapshot(this RequestPriceJson request, Guid listingId, string? soldBy, PriceSnapshot? latest)
    {
        return new PriceSnapshot
        {
            ListingId = listingId,
            CollectedAt = request.CollectedAt?.UtcDateTime ?? DateTime.UtcNow,
            CashPrice = request.CashPrice,
            InstallmentPrice = request.InstallmentPrice,
            InstallmentCount = request.InstallmentCount,
            ShippingPrice = request.ShippingPrice,
            InStock = request.InStock,
            SoldBy = soldBy,

            // O mesmo preço já conferido não volta a ser suspeito a cada coleta. Se mudar o vendedor, precisa
            // conferir de novo.
            IsConfirmed = latest is { IsConfirmed: true } &&
                latest.CashPrice == request.CashPrice &&
                string.Equals(latest.SoldBy, soldBy, StringComparison.OrdinalIgnoreCase)
        };
    }
}
