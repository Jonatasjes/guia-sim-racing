using GuiaSimRacing.Application.UseCases.Setups;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using Shouldly;
using ConnectionType = GuiaSimRacing.Domain.Enums.ConnectionType;
using Platform = GuiaSimRacing.Domain.Enums.Platform;

namespace Validators.Tests.Setups;

public class SetupCheckerTests
{
    private readonly WheelBase _base = new();
    private readonly SteeringWheel _wheel = new();
    private readonly Pedal _pedal = new();

    [Fact]
    public void NoIssues_WhenEverythingConnects()
    {
        var setup = Build(Platform.Pc | Platform.Ps5, Product(_base), Product(_wheel), Product(_pedal));

        // Uma ligação cadastrada em cada sentido.
        Check(setup, Link(_wheel, _base), Link(_base, _pedal)).ShouldBeEmpty();
    }

    [Fact]
    public void NoIssues_ForACompleteKitAlone()
    {
        Check(Build(Platform.Pc, Product(_base, _wheel, _pedal))).ShouldBeEmpty();
        Check(Build(Platform.Pc, Product(new WheelBase { IntegratedSteeringWheel = true }, _pedal))).ShouldBeEmpty();
    }

    [Fact]
    public void MissingPart_WhenThereIsNoBaseWheelOrPedals()
    {
        Check(Build(Platform.Pc, Product(new Cockpit()))).Select(issue => issue.ComponentType)
            .ShouldBe([ComponentType.WheelBase, ComponentType.SteeringWheel, ComponentType.Pedal]);
    }

    [Fact]
    public void NotCompatible_WhenThereIsNoLinkToTheBase()
    {
        var cockpit = new Cockpit();
        var setup = Build(Platform.Ps5, Product(_base, _wheel), Product(_pedal), Product(cockpit));

        // Os pedais cabem no cockpit, mas isso não diz que funcionam na base.
        var issue = Check(setup, Link(_pedal, cockpit)).ShouldHaveSingleItem();

        issue.Type.ShouldBe(SetupIssueType.NotCompatible);
        issue.ComponentType.ShouldBe(ComponentType.Pedal);
    }

    [Fact]
    public void UsbPedals_WorkWithoutTheBase_OnlyOnPc()
    {
        _pedal.Connection = ConnectionType.Usb;

        Check(Build(Platform.Pc, Product(_base, _wheel), Product(_pedal))).ShouldBeEmpty();
        Check(Build(Platform.Pc | Platform.Ps5, Product(_base, _wheel), Product(_pedal)))
            .ShouldHaveSingleItem().Type.ShouldBe(SetupIssueType.NotCompatible);
    }

    [Fact]
    public void MissingRequired_UntilTheRequiredPartIsInTheSetup()
    {
        var adapter = new Accessory { Brand = "Moza", Model = "Hub" };
        var link = Link(_pedal, _base);
        link.RequiredId = adapter.Id;
        link.Required = adapter;

        var issue = Check(Build(Platform.Ps5, Product(_base, _wheel), Product(_pedal)), link).ShouldHaveSingleItem();
        issue.Type.ShouldBe(SetupIssueType.MissingRequired);
        issue.RequiredName.ShouldBe("Moza Hub");

        Check(Build(Platform.Ps5, Product(_base, _wheel), Product(_pedal), Product(adapter)), link, Link(adapter, _base)).ShouldBeEmpty();
    }

    [Fact]
    public void PlatformNotSupported_ByTheBaseOrByTheLink()
    {
        var product = Product(_base, _wheel, _pedal);
        product.Platforms = Platform.Pc;
        Check(Build(Platform.Pc | Platform.Ps5, product)).ShouldHaveSingleItem().Platforms.ShouldBe([GuiaSimRacing.Communication.Enums.Platform.Ps5]);

        var link = Link(_pedal, _base);
        link.Platforms = Platform.Pc;
        var issue = Check(Build(Platform.Pc | Platform.Ps5, Product(_base, _wheel), Product(_pedal)), link).ShouldHaveSingleItem();
        issue.Type.ShouldBe(SetupIssueType.PlatformNotSupported);
        issue.ComponentType.ShouldBe(ComponentType.Pedal);
    }

    [Fact]
    public void NoPrice_ForProductsWithoutCurrentPrice()
    {
        var setup = Build(Platform.Pc, Product(_base, _wheel, _pedal));

        SetupChecker.Check(setup, [], new HashSet<Guid>()).ShouldHaveSingleItem().Type.ShouldBe(SetupIssueType.NoPrice);
    }

    [Fact]
    public void Options_AreCheckedAgainstTheSetup_ButAreNotRequired()
    {
        var cockpit = new Cockpit();
        var option = Product(cockpit);
        var setup = Build(Platform.Pc, Product(_base, _wheel, _pedal));
        AddOption(setup, option);
        var priced = new HashSet<Guid> { setup.Products.First().ProductId };

        // Sem preço, um opcional não é problema: ele não entra no total.
        SetupChecker.Check(setup, [Link(_base, cockpit)], priced).ShouldBeEmpty();
        SetupChecker.Check(setup, [], priced).ShouldHaveSingleItem().Type.ShouldBe(SetupIssueType.NotCompatible);

        option.IsActive = false;
        setup.IsComplete().ShouldBeTrue();
    }

    [Fact]
    public void Options_DoNotFillAMissingPart()
    {
        var setup = Build(Platform.Pc, Product(_base, _wheel));
        AddOption(setup, Product(_pedal));

        Check(setup, Link(_pedal, _base)).ShouldHaveSingleItem().ComponentType.ShouldBe(ComponentType.Pedal);
    }

    [Fact]
    public void IsComplete_OnlyWithEveryProductActive()
    {
        var setup = Build(Platform.Pc, Product(_base), Product(_wheel));
        setup.IsComplete().ShouldBeTrue();

        setup.Products.First().Product.IsActive = false;
        setup.IsComplete().ShouldBeFalse();

        setup.Products.First().Product.IsActive = true;
        setup.Products.Remove(setup.Products.Last());
        setup.IsComplete().ShouldBeFalse();
    }

    private static List<ResponseSetupIssueJson> Check(Setup setup, params Compatibility[] links) =>
        SetupChecker.Check(setup, [.. links], setup.Products.Select(product => product.ProductId).ToHashSet());

    private static Setup Build(Platform platforms, params Product[] products)
    {
        var setup = new Setup { Platforms = platforms };
        setup.SetProducts(products.Select(product => product.Id).ToList(), []);

        foreach (var setupProduct in setup.Products)
            setupProduct.Product = products.Single(product => product.Id == setupProduct.ProductId);

        return setup;
    }

    private static void AddOption(Setup setup, Product product)
    {
        var products = setup.Products.Select(item => item.ProductId).ToList();
        setup.SetProducts(products, [(product.Id, "Outra opção")]);
        setup.Products.Single(item => item.ProductId == product.Id).Product = product;
    }

    private static Product Product(params Component[] parts) => new()
    {
        Platforms = Platform.Pc | Platform.Ps5,
        Components = parts.Select(part => new ProductComponent { ComponentId = part.Id, Component = part }).ToList()
    };

    private static Compatibility Link(Component source, Component target) => new() { SourceId = source.Id, TargetId = target.Id };
}
