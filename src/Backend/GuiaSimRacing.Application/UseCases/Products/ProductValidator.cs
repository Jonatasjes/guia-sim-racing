using FluentValidation;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Products;

public class ProductValidator : AbstractValidator<RequestProductJson>
{
    public ProductValidator()
    {
        RuleFor(product => product.Name)
            .NotEmpty().WithMessage(ResourceMessagesException.NAME_REQUIRED)
            .MaximumLength(200).WithMessage(ResourceMessagesException.PRODUCT_NAME_MAX_LENGTH);

        RuleFor(product => product.Brand)
            .MaximumLength(100).WithMessage(ResourceMessagesException.PRODUCT_BRAND_MAX_LENGTH);

        RuleFor(product => product.Model)
            .MaximumLength(150).WithMessage(ResourceMessagesException.PRODUCT_MODEL_MAX_LENGTH);

        RuleFor(product => product.Tier)
            .IsInEnum().WithMessage(ResourceMessagesException.PRODUCT_TIER_INVALID);

        When(product => string.IsNullOrWhiteSpace(product.YoutubeUrl) == false, () =>
        {
            RuleFor(product => product.YoutubeUrl)
                .Must(BeAValidHttpUrl).WithMessage(ResourceMessagesException.PRODUCT_YOUTUBE_URL_INVALID);
        });

        When(product => string.IsNullOrWhiteSpace(product.ImageUrl) == false, () =>
        {
            RuleFor(product => product.ImageUrl)
                .Must(BeAValidHttpUrl).WithMessage(ResourceMessagesException.PRODUCT_IMAGE_URL_INVALID);
        });
    }

    private static bool BeAValidHttpUrl(string? url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
