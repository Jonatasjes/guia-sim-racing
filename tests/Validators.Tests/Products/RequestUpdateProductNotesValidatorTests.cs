using GuiaSimRacing.Application.UseCases.Products.UpdateNotes;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;
using Shouldly;

namespace Validators.Tests.Products;

public class RequestUpdateProductNotesValidatorTests
{
    [Theory]
    [InlineData("Conjunto com base, volante e pedais.\nIdeal para mesa.")]
    [InlineData(null)]
    [InlineData("")]
    public void Success(string? notes)
    {
        var result = new RequestUpdateProductNotesValidator().Validate(new RequestUpdateProductNotesJson { Notes = notes });

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Error_WhenTooLong()
    {
        var notes = new string('a', RequestUpdateProductNotesValidator.NOTES_MAX_LENGTH + 1);

        var result = new RequestUpdateProductNotesValidator().Validate(new RequestUpdateProductNotesJson { Notes = notes });

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldHaveSingleItem();
        result.Errors[0].ErrorMessage.ShouldBe(
            string.Format(ResourceMessagesException.PRODUCT_NOTES_MAX_LENGTH, RequestUpdateProductNotesValidator.NOTES_MAX_LENGTH));
    }
}
