using FluentValidation;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Sellers;

public class RequestSellerValidator : AbstractValidator<RequestSellerJson>
{
    public const int NAME_MAX_LENGTH = 100;
    public const int WEBSITE_URL_MAX_LENGTH = 500;

    public RequestSellerValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty().WithMessage(ResourceMessagesException.SELLER_NAME_REQUIRED)
            .MaximumLength(NAME_MAX_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.SELLER_NAME_MAX_LENGTH, NAME_MAX_LENGTH));

        RuleFor(request => request.Type)
            .IsInEnum().WithMessage(ResourceMessagesException.SELLER_TYPE_INVALID);

        When(request => string.IsNullOrWhiteSpace(request.WebsiteUrl) == false, () =>
        {
            RuleFor(request => request.WebsiteUrl)
                .Must(url => HttpUrlRules.IsValid(url!.Trim(), WEBSITE_URL_MAX_LENGTH))
                .WithMessage(string.Format(ResourceMessagesException.SELLER_WEBSITE_INVALID, WEBSITE_URL_MAX_LENGTH));
        });
    }
}
