using GuiaSimRacing.Application.UseCases.Setups;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Exceptions;
using Shouldly;

namespace Validators.Tests.Setups;

public class RequestSetupValidatorTests
{
    [Fact]
    public void Success() => ErrorsOf(Build()).ShouldBeEmpty();

    [Fact]
    public void Platforms_AreOptionalOnlyForDrafts()
    {
        var request = Build();
        request.Platforms = [];
        ErrorsOf(request).ShouldBe([ResourceMessagesException.SETUP_PLATFORMS_REQUIRED]);

        request.Status = SetupStatus.Draft;
        ErrorsOf(request).ShouldBeEmpty();
    }

    [Fact]
    public void Error_WhenTitleSlugOrProductsAreInvalid()
    {
        var request = Build();
        request.Title = " ";
        request.Slug = "Até 3 mil";
        request.ProductIds = [];

        ErrorsOf(request).ShouldBe(
            [
                ResourceMessagesException.SETUP_TITLE_REQUIRED,
                ResourceMessagesException.SETUP_SLUG_INVALID,
                ResourceMessagesException.SETUP_PRODUCTS_REQUIRED
            ]);
    }

    [Fact]
    public void Error_WhenProductIsRepeated()
    {
        var request = Build();
        request.ProductIds.Add(request.ProductIds[0]);

        ErrorsOf(request).ShouldBe([ResourceMessagesException.SETUP_PRODUCTS_DUPLICATED]);
    }

    [Fact]
    public void Error_WhenOptionIsAlreadyInTheSetupOrNoteIsTooLong()
    {
        var request = Build();
        request.Options = [new RequestSetupOptionJson { ProductId = request.ProductIds[0], Note = new string('a', 201) }];

        ErrorsOf(request).ShouldBe(
            [
                ResourceMessagesException.SETUP_PRODUCTS_DUPLICATED,
                string.Format(ResourceMessagesException.SETUP_NOTE_MAX_LENGTH, 200)
            ]);
    }

    private static List<string> ErrorsOf(RequestSetupJson request) =>
        new RequestSetupValidator().Validate(request).Errors.Select(error => error.ErrorMessage).ToList();

    private static RequestSetupJson Build() => new()
    {
        Title = "Primeiro direct drive",
        Slug = "primeiro-direct-drive",
        Status = SetupStatus.Published,
        Platforms = [Platform.Pc],
        ProductIds = [Guid.NewGuid()]
    };
}
