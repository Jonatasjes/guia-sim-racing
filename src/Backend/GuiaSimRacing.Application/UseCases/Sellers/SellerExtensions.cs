using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Seller;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;
using DomainEnums = GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Application.UseCases.Sellers;

/// <summary>Validação e conversões compartilhadas pelos casos de uso de loja.</summary>
internal static class SellerExtensions
{
    /// <param name="ignoredId">Loja que está sendo editada e pode manter o próprio nome.</param>
    public static async Task ValidateAndThrowOnFailures(this RequestSellerJson request, ISellerReadOnlyRepository repository, Guid? ignoredId)
    {
        var result = new RequestSellerValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());

        var name = request.Name.Trim();

        if (await repository.ExistsByName(name, ignoredId))
            throw new ErrorOnValidationException([string.Format(ResourceMessagesException.SELLER_NAME_ALREADY_EXISTS, name)]);
    }

    public static void CopyFrom(this Seller seller, RequestSellerJson request)
    {
        seller.Name = request.Name.Trim();
        seller.WebsiteUrl = string.IsNullOrWhiteSpace(request.WebsiteUrl) ? null : request.WebsiteUrl.Trim();
        seller.Type = (DomainEnums.SellerType)request.Type;
        seller.IsActive = request.IsActive;
    }

    /// <param name="listings">Todos os anúncios da loja.</param>
    public static ResponseSellerJson ToResponse(this Seller seller, IEnumerable<PricedListing> listings)
    {
        var all = listings.ToList();

        return new ResponseSellerJson
        {
            Id = seller.Id,
            Name = seller.Name,
            WebsiteUrl = seller.WebsiteUrl,
            Type = (SellerType)seller.Type,
            IsActive = seller.IsActive,
            ListingCount = all.Count(listing => listing.Current.Listing.IsActive),
            OutdatedCount = all.Count(listing => listing.Status == ListingStatus.Outdated),
            LastCollectedAt = all.Max(listing => listing.Current.LatestPrice?.CollectedAt)
        };
    }
}
