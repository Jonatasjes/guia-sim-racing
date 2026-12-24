using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Seller;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Listings;

/// <summary>Validação e conversões compartilhadas pelos casos de uso de anúncio.</summary>
internal static class ListingExtensions
{
    /// <summary>Valida os campos e confere no banco se a loja existe e se o link não está repetido no produto.</summary>
    /// <param name="ignoredId">Anúncio que está sendo editado e pode manter o próprio link.</param>
    public static async Task ValidateAndThrowOnFailures(
        this RequestListingJson request,
        Guid productId,
        ISellerReadOnlyRepository sellerRepository,
        IListingReadOnlyRepository listingRepository,
        Guid? ignoredId)
    {
        var result = new RequestListingValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());

        if (await sellerRepository.ExistsById(request.SellerId) == false)
            throw new ErrorOnValidationException([ResourceMessagesException.SELLER_NOT_FOUND]);

        if (await listingRepository.Exists(productId, request.SellerId, request.Url.Trim(), ignoredId))
            throw new ErrorOnValidationException([ResourceMessagesException.LISTING_ALREADY_EXISTS]);
    }

    public static void CopyFrom(this Listing listing, RequestListingJson request)
    {
        listing.SellerId = request.SellerId;
        listing.Url = request.Url.Trim();
        listing.AffiliateUrl = string.IsNullOrWhiteSpace(request.AffiliateUrl) ? null : request.AffiliateUrl.Trim();
        listing.SellerProductCode = string.IsNullOrWhiteSpace(request.SellerProductCode) ? null : request.SellerProductCode.Trim();
        listing.IsActive = request.IsActive;
    }
}
