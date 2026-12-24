using GuiaSimRacing.Application.UseCases.Comparisons;
using Shouldly;

namespace Validators.Tests.Comparisons;

public class ComparisonSlugTests
{
    [Theory]
    [InlineData("Moza R5 vs R9", "moza-r5-vs-r9")]
    [InlineData("Moza R5 × R9: qual é melhor?", "moza-r5-r9-qual-e-melhor")]
    [InlineData("  Câmbio & Freio de mão  ", "cambio-freio-de-mao")]
    [InlineData("?!", "")]
    public void FromTitle(string title, string expected)
    {
        ComparisonSlug.FromTitle(title).ShouldBe(expected);
    }

    [Fact]
    public void FromTitle_WhenTooLong_IsCutAndStillValid()
    {
        var title = new string('a', ComparisonSlug.MAX_LENGTH - 1) + " bbb";

        var slug = ComparisonSlug.FromTitle(title);

        slug.Length.ShouldBeLessThanOrEqualTo(ComparisonSlug.MAX_LENGTH);
        ComparisonSlug.IsValid(slug).ShouldBeTrue();
    }
}
