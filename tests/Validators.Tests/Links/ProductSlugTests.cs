using GuiaSimRacing.Domain.Links;
using Shouldly;

namespace Validators.Tests.Links;

public class ProductSlugTests
{
    [Fact]
    public void ComesFromTheName()
    {
        ProductSlug.Create("Volante Logitech G923 TRUEFORCE para Xbox e PC", "941-000157", new HashSet<string>())
            .ShouldBe("volante-logitech-g923-trueforce-para-xbox-e-pc");
    }

    [Fact]
    public void WhenRepeated_AddsTheSkuAndThenANumber()
    {
        var taken = new HashSet<string>();

        ProductSlug.Create("Base R5", "MZ.1", taken).ShouldBe("base-r5");
        ProductSlug.Create("Base R5", "MZ.1", taken).ShouldBe("base-r5-mz-1");
        ProductSlug.Create("Base R5", "MZ-1", taken).ShouldBe("base-r5-mz-1-2");
        ProductSlug.Create("Base R5", "MZ/1", taken).ShouldBe("base-r5-mz-1-3");
    }

    [Theory]
    [InlineData("???", "ABC", "abc")]
    [InlineData("???", "---", "produto")]
    public void WhenTheNameHasNoLetters(string name, string sku, string expected)
    {
        ProductSlug.Create(name, sku, new HashSet<string>()).ShouldBe(expected);
    }

    [Fact]
    public void FitsTheColumn()
    {
        var name = new string('a', 200);
        var sku = new string('b', 60);
        var taken = new HashSet<string>();

        for (var index = 0; index < 20; index++)
            ProductSlug.Create(name, sku, taken).Length.ShouldBeLessThanOrEqualTo(ProductSlug.MAX_LENGTH);
    }
}
