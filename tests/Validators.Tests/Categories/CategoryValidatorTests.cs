using CommonTestUtilities.Requests;
using GuiaSimRacing.Application.UseCases.Categories;
using GuiaSimRacing.Exceptions;
using Shouldly;

namespace Validators.Tests.Categories;

public class CategoryValidatorTests
{
    [Fact]
    public void Success()
    {
        var validator = new CategoryValidator();

        var request = RequestCategoryJsonBuilder.Build();

        var result = validator.Validate(request);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenNameIsEmpty()
    {
        var validator = new CategoryValidator();

        var request = RequestCategoryJsonBuilder.Build();
        request.Name = string.Empty;

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.NAME_REQUIRED));
        });
    }

    [Fact]
    public void Validate_ShouldHaveError_WhenNameIsTooLong()
    {
        var validator = new CategoryValidator();

        var request = RequestCategoryJsonBuilder.Build();
        request.Name = new string('a', 101);

        var result = validator.Validate(request);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldSatisfyAllConditions(errors =>
        {
            errors.Count.ShouldBe(1);
            errors.ShouldContain(e => e.ErrorMessage.Equals(ResourceMessagesException.CATEGORY_NAME_MAX_LENGTH));
        });
    }
}
