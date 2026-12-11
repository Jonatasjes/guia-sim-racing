using FluentValidation;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;

namespace GuiaSimRacing.Application.UseCases.Categories;

public class CategoryValidator : AbstractValidator<RequestCategoryJson>
{
    public CategoryValidator()
    {
        RuleFor(category => category.Name)
            .NotEmpty().WithMessage(ResourceMessagesException.NAME_REQUIRED)
            .MaximumLength(100).WithMessage(ResourceMessagesException.CATEGORY_NAME_MAX_LENGTH);
    }
}
