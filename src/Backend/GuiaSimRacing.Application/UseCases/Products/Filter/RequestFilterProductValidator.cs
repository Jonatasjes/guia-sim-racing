using FluentValidation;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Products.Filter;

public class RequestFilterProductValidator : AbstractValidator<RequestFilterProductJson>
{
    public const int SEARCH_MAX_LENGTH = 100;

    public RequestFilterProductValidator()
    {
        RuleFor(filter => filter.Search)
            .MaximumLength(SEARCH_MAX_LENGTH).WithMessage(ResourceMessagesException.FILTER_SEARCH_MAX_LENGTH);

        RuleForEach(filter => filter.ProductTypes).IsInEnum().WithMessage(ResourceMessagesException.FILTER_VALUE_INVALID);
        RuleForEach(filter => filter.Platforms).IsInEnum().WithMessage(ResourceMessagesException.FILTER_VALUE_INVALID);
        RuleForEach(filter => filter.TargetLevels).IsInEnum().WithMessage(ResourceMessagesException.FILTER_VALUE_INVALID);
        RuleForEach(filter => filter.Statuses).IsInEnum().WithMessage(ResourceMessagesException.FILTER_VALUE_INVALID);

        RuleFor(filter => filter.Sort).IsInEnum().WithMessage(ResourceMessagesException.FILTER_VALUE_INVALID);

        RuleFor(filter => filter.MinPeakTorqueNm).GreaterThanOrEqualTo(0).WithMessage(ResourceMessagesException.FILTER_VALUE_NEGATIVE);
        RuleFor(filter => filter.MaxPeakTorqueNm).GreaterThanOrEqualTo(0).WithMessage(ResourceMessagesException.FILTER_VALUE_NEGATIVE);
        RuleFor(filter => filter.MinLoadCellCapacityKg).GreaterThanOrEqualTo(0).WithMessage(ResourceMessagesException.FILTER_VALUE_NEGATIVE);
        RuleFor(filter => filter.MaxLoadCellCapacityKg).GreaterThanOrEqualTo(0).WithMessage(ResourceMessagesException.FILTER_VALUE_NEGATIVE);

        RuleFor(filter => filter.MinPrice).GreaterThanOrEqualTo(0).WithMessage(ResourceMessagesException.FILTER_VALUE_NEGATIVE);
        RuleFor(filter => filter.MaxPrice).GreaterThanOrEqualTo(0).WithMessage(ResourceMessagesException.FILTER_VALUE_NEGATIVE);

        RuleFor(filter => filter)
            .Must(filter => filter.MinPeakTorqueNm is null || filter.MaxPeakTorqueNm is null || filter.MinPeakTorqueNm <= filter.MaxPeakTorqueNm)
            .WithMessage(ResourceMessagesException.FILTER_PEAK_TORQUE_RANGE_INVALID);

        RuleFor(filter => filter)
            .Must(filter => filter.MinLoadCellCapacityKg is null || filter.MaxLoadCellCapacityKg is null || filter.MinLoadCellCapacityKg <= filter.MaxLoadCellCapacityKg)
            .WithMessage(ResourceMessagesException.FILTER_LOAD_CELL_RANGE_INVALID);

        RuleFor(filter => filter)
            .Must(filter => filter.MinPrice is null || filter.MaxPrice is null || filter.MinPrice <= filter.MaxPrice)
            .WithMessage(ResourceMessagesException.FILTER_PRICE_RANGE_INVALID);
    }
}
