using FluentValidation;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Listings;

public class RequestListingValidator : AbstractValidator<RequestListingJson>
{
    public const int URL_MAX_LENGTH = 1000;
    public const int SELLER_PRODUCT_CODE_MAX_LENGTH = 100;

    public RequestListingValidator()
    {
        RuleFor(request => request.Url)
            .Must(url => HttpUrlRules.IsValid(url?.Trim(), URL_MAX_LENGTH))
            .WithMessage(string.Format(ResourceMessagesException.LISTING_URL_INVALID, URL_MAX_LENGTH));

        When(request => string.IsNullOrWhiteSpace(request.AffiliateUrl) == false, () =>
        {
            RuleFor(request => request.AffiliateUrl)
                .Must(url => HttpUrlRules.IsValid(url!.Trim(), URL_MAX_LENGTH))
                .WithMessage(string.Format(ResourceMessagesException.LISTING_AFFILIATE_URL_INVALID, URL_MAX_LENGTH));
        });

        RuleFor(request => request.SellerProductCode)
            .MaximumLength(SELLER_PRODUCT_CODE_MAX_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.LISTING_SELLER_CODE_MAX_LENGTH, SELLER_PRODUCT_CODE_MAX_LENGTH));
    }
}
