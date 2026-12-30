using GuiaSimRacing.Application.UseCases.Products;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using DomainEnums = GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Application.UseCases.Setups;

/// <summary>
/// Confere se as peças do setup funcionam juntas, pelas compatibilidades do catálogo. É um aviso, não um
/// bloqueio: o catálogo pode não ter uma compatibilidade que existe.
/// </summary>
public static class SetupChecker
{
    /// <param name="setup">Com os produtos e os componentes carregados.</param>
    /// <param name="compatibilities">As que envolvem as peças do setup, com a peça obrigatória carregada.</param>
    /// <param name="pricedProductIds">Produtos com preço atual.</param>
    public static List<ResponseSetupIssueJson> Check(
        Setup setup, List<Compatibility> compatibilities, IReadOnlySet<Guid> pricedProductIds)
    {
        var items = setup.Products.OrderBy(setupProduct => setupProduct.DisplayOrder).ToList();
        var products = items.Where(item => item.IsOptional == false).Select(item => item.Product).ToList();
        var parts = products.SelectMany(Parts).ToList();
        var issues = MissingParts(parts).ToList();

        foreach (var product in products)
        {
            if (pricedProductIds.Contains(product.Id) == false)
                issues.Add(new ResponseSetupIssueJson { Type = SetupIssueType.NoPrice, ProductId = product.Id });

            issues.AddRange(CheckProduct(setup, product, parts, compatibilities));
        }

        // Cada opcional é conferido com o setup, e não com os outros opcionais: ele pode ser comprado sem eles.
        foreach (var product in items.Where(item => item.IsOptional).Select(item => item.Product))
            issues.AddRange(CheckProduct(setup, product, parts.Union(Parts(product)).ToList(), compatibilities));

        return issues;
    }

    private static IEnumerable<ResponseSetupIssueJson> MissingParts(List<Component> parts)
    {
        var hasWheel = parts.Any(part => part is SteeringWheel or WheelBase { IntegratedSteeringWheel: true });

        if (parts.OfType<WheelBase>().Any() == false)
            yield return Missing(ComponentType.WheelBase);

        if (hasWheel == false)
            yield return Missing(ComponentType.SteeringWheel);

        if (parts.OfType<Pedal>().Any() == false)
            yield return Missing(ComponentType.Pedal);
    }

    private static IEnumerable<ResponseSetupIssueJson> CheckProduct(
        Setup setup, Product product, List<Component> setupParts, List<Compatibility> compatibilities)
    {
        var ownParts = Parts(product).ToList();

        // A base manda na plataforma, e as peças que vêm com ela já funcionam juntas.
        if (ownParts.OfType<WheelBase>().Any())
        {
            var missing = setup.Platforms & ~product.Platforms;

            if (missing != DomainEnums.Platform.None)
                yield return PlatformIssue(product, missing);

            yield break;
        }

        // Sozinho não há com o que combinar; a falta das outras peças já foi avisada.
        if (setupParts.Count == ownParts.Count)
            yield break;

        var peripherals = ownParts.Where(IsPeripheral).ToList();

        if (peripherals.Count == 0)
        {
            // Cockpit, banco, suporte ou acessório: basta combinar com alguma outra peça.
            var others = setupParts.Except(ownParts).ToList();

            if (CheckLink(setup, product, ownParts, others, setupParts, compatibilities) is { } issue)
                yield return issue;

            yield break;
        }

        foreach (var part in peripherals)
        {
            if (WorksAloneOnPc(setup, product, part))
                continue;

            // O aro se prende ao hub; o resto se liga à base.
            List<Component> targets = part is SteeringWheel { ItemType: DomainEnums.SteeringWheelItemType.RimOnly }
                ? setupParts.OfType<SteeringWheel>().Where(wheel => wheel != part).ToList<Component>()
                : setupParts.OfType<WheelBase>().ToList<Component>();

            // Sem base no setup, o aviso é o da base que falta.
            if (targets.Count == 0)
                continue;

            if (CheckLink(setup, product, [part], targets, setupParts, compatibilities) is { } issue)
                yield return issue;
        }
    }

    private static ResponseSetupIssueJson? CheckLink(
        Setup setup, Product product, List<Component> from, List<Component> to, List<Component> setupParts, List<Compatibility> compatibilities)
    {
        var fromIds = from.Select(part => part.Id).ToHashSet();
        var toIds = to.Select(part => part.Id).ToHashSet();
        var setupIds = setupParts.Select(part => part.Id).ToHashSet();
        var type = from.Count == 1 ? (ComponentType?)from[0].ComponentType : null;

        // Vale nos dois sentidos: tanto faz quem está como origem ou destino.
        var links = compatibilities
            .Where(link =>
                (fromIds.Contains(link.SourceId) && toIds.Contains(link.TargetId)) ||
                (fromIds.Contains(link.TargetId) && toIds.Contains(link.SourceId)))
            .ToList();

        if (links.Count == 0)
            return new ResponseSetupIssueJson { Type = SetupIssueType.NotCompatible, ProductId = product.Id, ComponentType = type };

        var usable = links.Where(link => link.RequiredId is null || setupIds.Contains(link.RequiredId.Value)).ToList();

        if (usable.Count == 0)
        {
            var required = links[0].Required;

            return new ResponseSetupIssueJson
            {
                Type = SetupIssueType.MissingRequired,
                ProductId = product.Id,
                ComponentType = type,
                RequiredName = required is null ? null : $"{required.Brand} {required.Model}"
            };
        }

        // Sem plataforma informada, a ligação vale para todas.
        if (usable.Any(link => link.Platforms == DomainEnums.Platform.None))
            return null;

        var supported = usable.Aggregate(DomainEnums.Platform.None, (all, link) => all | link.Platforms);
        var missing = setup.Platforms & ~supported;

        return missing == DomainEnums.Platform.None ? null : PlatformIssue(product, missing, type);
    }

    /// <summary>No PC, pedais, câmbio e freio de mão USB ligam direto no computador, sem depender da base.</summary>
    private static bool WorksAloneOnPc(Setup setup, Product product, Component part) =>
        part is not SteeringWheel &&
        setup.Platforms == DomainEnums.Platform.Pc &&
        (part.Connection | product.Connection).HasFlag(DomainEnums.ConnectionType.Usb);

    private static bool IsPeripheral(Component part) => part is SteeringWheel or Pedal or Shifter or Handbrake;

    private static IEnumerable<Component> Parts(Product product) =>
        product.Components.Select(productComponent => productComponent.Component);

    private static ResponseSetupIssueJson Missing(ComponentType type) =>
        new() { Type = SetupIssueType.MissingPart, ComponentType = type };

    private static ResponseSetupIssueJson PlatformIssue(Product product, DomainEnums.Platform missing, ComponentType? type = null) => new()
    {
        Type = SetupIssueType.PlatformNotSupported,
        ProductId = product.Id,
        ComponentType = type,
        Platforms = missing.ToFlagList<DomainEnums.Platform, Platform>()
    };
}
