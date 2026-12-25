using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Enums;
using Shouldly;

namespace Validators.Tests.Comparisons;

public class ComparisonVisibilityTests
{
    [Fact]
    public void InactiveProductsDoNotCount()
    {
        Build((ProductType.WheelBase, true), (ProductType.WheelBase, true)).HasValidProducts().ShouldBeTrue();
        Build((ProductType.WheelBase, true), (ProductType.WheelBase, false)).HasValidProducts().ShouldBeFalse();
        Build((ProductType.WheelBase, true), (ProductType.WheelBase, true), (ProductType.Kit, false)).HasValidProducts().ShouldBeTrue();
        Build((ProductType.WheelBase, true), (ProductType.WheelBase, true), (ProductType.Kit, true)).HasValidProducts().ShouldBeFalse();
        Build().HasValidProducts().ShouldBeFalse();
    }

    [Fact]
    public void RemoveInactiveProducts_KeepsTheOthers()
    {
        var comparison = Build((ProductType.WheelBase, true), (ProductType.WheelBase, false), (ProductType.WheelBase, true));

        comparison.RemoveInactiveProducts();

        comparison.Products.Select(product => product.DisplayOrder).ShouldBe([(short)0, (short)2]);
    }

    private static Comparison Build(params (ProductType Type, bool IsActive)[] products) => new()
    {
        Products = products
            .Select((product, index) => new ComparisonProduct
            {
                DisplayOrder = (short)index,
                Product = new Product { ProductType = product.Type, IsActive = product.IsActive }
            })
            .ToList()
    };
}
