using GuiaSimRacing.Application.UseCases.Products;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Entities;
using CommunicationEnums = GuiaSimRacing.Communication.Enums;

namespace GuiaSimRacing.Application.UseCases.Prices;

internal static class PriceExtensions
{
    /// <summary>Se a última coleta deu erro. Um erro mais antigo que o último preço já foi resolvido.</summary>
    public static bool HasCollectionError(this CurrentListingDto current) =>
        current.Listing.LastErrorAt is { } errorAt &&
        (current.LatestPrice is null || errorAt > current.LatestPrice.CollectedAt);

    /// <param name="pricing">Null quando o produto não tem nenhum anúncio.</param>
    public static T ToPricingResponse<T>(this Product product, ProductPricing? pricing) where T : ResponseProductPricingJson, new() => new()
    {
        Product = product.ToSummaryResponse(),
        BestPrice = pricing?.Best?.Current.ToBestPriceResponse(),
        AveragePrice = pricing?.Average,
        SellerCount = pricing?.SellerCount ?? 0,
        LastCollectedAt = pricing?.LastCollectedAt,
        OutdatedCount = pricing?.OutdatedCount ?? 0,
        SuspiciousCount = pricing?.SuspiciousCount ?? 0
    };

    public static ResponseListingJson ToResponse(this PricedListing priced)
    {
        var (listing, seller, latestPrice) = priced.Current;
        var hasError = priced.Current.HasCollectionError();

        return new ResponseListingJson
        {
            Id = listing.Id,
            ProductId = listing.ProductId,
            SellerId = seller.Id,
            SellerName = seller.Name,
            SellerType = (CommunicationEnums.SellerType)seller.Type,
            Url = listing.Url,
            AffiliateUrl = listing.AffiliateUrl,
            SellerProductCode = listing.SellerProductCode,
            IsActive = listing.IsActive,
            Status = priced.Status,
            LatestPrice = latestPrice?.ToResponse(),
            LastError = hasError ? listing.LastError : null,
            LastErrorAt = hasError ? listing.LastErrorAt : null
        };
    }

    public static ResponsePriceJson ToResponse(this PriceSnapshot price) => new()
    {
        Id = price.Id,
        CollectedAt = price.CollectedAt,
        CashPrice = price.CashPrice,
        InstallmentPrice = price.InstallmentPrice,
        InstallmentCount = price.InstallmentCount,
        ShippingPrice = price.ShippingPrice,
        InStock = price.InStock,
        SoldBy = price.SoldBy,
        IsConfirmed = price.IsConfirmed
    };

    public static ResponseBestPriceJson ToBestPriceResponse(this CurrentListingDto current) => new()
    {
        ListingId = current.Listing.Id,
        SellerId = current.Seller.Id,
        SellerName = current.Seller.Name,
        SoldBy = current.LatestPrice!.SoldBy,
        Url = current.Listing.Url,
        AffiliateUrl = current.Listing.AffiliateUrl,
        CashPrice = current.LatestPrice.CashPrice,
        InstallmentPrice = current.LatestPrice.InstallmentPrice,
        InstallmentCount = current.LatestPrice.InstallmentCount,
        ShippingPrice = current.LatestPrice.ShippingPrice,
        CollectedAt = current.LatestPrice.CollectedAt
    };
}
