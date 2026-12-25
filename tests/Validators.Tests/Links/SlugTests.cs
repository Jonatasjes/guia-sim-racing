using GuiaSimRacing.Domain.Links;
using Shouldly;

namespace Validators.Tests.Links;

public class SlugTests
{
    [Theory]
    [InlineData("Moza R5 vs R9", "moza-r5-vs-r9")]
    [InlineData("Moza R5 × R9: qual é melhor?", "moza-r5-r9-qual-e-melhor")]
    [InlineData("  Câmbio & Freio de mão  ", "cambio-freio-de-mao")]
    [InlineData("?!", "")]
    public void From(string title, string expected)
    {
        Slug.From(title).ShouldBe(expected);
    }

    [Fact]
    public void From_WhenTooLong_IsCutAndStillValid()
    {
        var title = new string('a', Slug.MAX_LENGTH - 1) + " bbb";

        var slug = Slug.From(title);

        slug.Length.ShouldBeLessThanOrEqualTo(Slug.MAX_LENGTH);
        Slug.IsValid(slug).ShouldBeTrue();
    }
}
