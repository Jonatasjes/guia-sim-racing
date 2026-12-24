using FluentValidation;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Listings.AddPrice;

public class RequestPriceValidator : AbstractValidator<RequestPriceJson>
{
    public const int SOLD_BY_MAX_LENGTH = 100;

    /// <summary>Folga para o relógio de quem coleta estar um pouco adiantado.</summary>
    private static readonly TimeSpan CLOCK_TOLERANCE = TimeSpan.FromMinutes(5);

    public RequestPriceValidator()
    {
        RuleFor(request => request.CashPrice)
            .GreaterThan(0).WithMessage(ResourceMessagesException.PRICE_VALUE_INVALID)
            .PrecisionScale(10, 2, ignoreTrailingZeros: true).WithMessage(ResourceMessagesException.PRICE_VALUE_INVALID);

        RuleFor(request => request.InstallmentPrice)
            .GreaterThan(0).WithMessage(ResourceMessagesException.PRICE_VALUE_INVALID)
            .PrecisionScale(10, 2, ignoreTrailingZeros: true).WithMessage(ResourceMessagesException.PRICE_VALUE_INVALID);

        RuleFor(request => request.InstallmentCount)
            .GreaterThan((short)0).WithMessage(ResourceMessagesException.PRICE_INSTALLMENTS_INVALID);

        RuleFor(request => request)
            .Must(request => request.InstallmentPrice.HasValue == request.InstallmentCount.HasValue)
            .WithMessage(ResourceMessagesException.PRICE_INSTALLMENTS_INVALID);

        RuleFor(request => request.ShippingPrice)
            .GreaterThanOrEqualTo(0).WithMessage(ResourceMessagesException.PRICE_SHIPPING_INVALID)
            .PrecisionScale(10, 2, ignoreTrailingZeros: true).WithMessage(ResourceMessagesException.PRICE_SHIPPING_INVALID);

        RuleFor(request => request.SoldBy)
            .MaximumLength(SOLD_BY_MAX_LENGTH)
            .WithMessage(string.Format(ResourceMessagesException.PRICE_SOLD_BY_MAX_LENGTH, SOLD_BY_MAX_LENGTH));

        RuleFor(request => request.CollectedAt)
            .Must(collectedAt => collectedAt is null || collectedAt <= DateTimeOffset.UtcNow + CLOCK_TOLERANCE)
            .WithMessage(ResourceMessagesException.PRICE_COLLECTED_AT_FUTURE);
    }
}
