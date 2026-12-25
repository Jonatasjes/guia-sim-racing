using GuiaSimRacing.Domain.Entities;
using Shouldly;

namespace Validators.Tests.Products;

public class ReviewPublishedAtTests
{
    private static readonly DateTime FIRST = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime LATER = FIRST.AddDays(10);

    [Fact]
    public void KeepsTheFirstDateWhileThereIsAReview()
    {
        var product = new Product();

        product.SetReviewContent("<p>texto</p>", FIRST);
        product.SetReviewContent("<p>texto corrigido</p>", LATER);
        product.SetYoutubeUrl("https://youtu.be/abc", LATER);
        product.SetReviewContent(null, LATER);

        product.ReviewPublishedAt.ShouldBe(FIRST);
    }

    [Fact]
    public void IsClearedWithTheReview()
    {
        var product = new Product();

        product.SetYoutubeUrl("https://youtu.be/abc", FIRST);
        product.SetYoutubeUrl(null, FIRST);
        product.ReviewPublishedAt.ShouldBeNull();

        product.SetReviewContent("<p>texto</p>", LATER);
        product.ReviewPublishedAt.ShouldBe(LATER);
    }
}
