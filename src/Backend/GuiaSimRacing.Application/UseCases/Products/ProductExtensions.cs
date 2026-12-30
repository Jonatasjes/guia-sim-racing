using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Entities;
using CommunicationEnums = GuiaSimRacing.Communication.Enums;
using DomainEnums = GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Application.UseCases.Products;

internal static class ProductExtensions
{
    public static ResponseProductSummaryJson ToSummaryResponse(this Product product) =>
        product.ToSummaryResponse<ResponseProductSummaryJson>();

    /// <param name="pricing">Null quando o produto não tem nenhum anúncio.</param>
    internal static ResponseProductCardJson ToCardResponse(this Product product, ProductPricing? pricing)
    {
        var components = product.Components.Select(productComponent => productComponent.Component).ToList();
        var response = product.ToSummaryResponse<ResponseProductCardJson>();

        response.BestPrice = pricing?.Best?.Current.ToBestPriceResponse();
        response.PeakTorqueNm = components.OfType<WheelBase>().Max(wheelBase => (decimal?)wheelBase.PeakTorqueNm);
        response.LoadCellCapacityKg = components.OfType<Pedal>().Max(pedal => (decimal?)pedal.LoadCellCapacityKg);

        return response;
    }

    /// <summary>Só para produtos com review.</summary>
    internal static ResponseProductReviewJson ToReviewResponse(this Product product)
    {
        var response = product.ToSummaryResponse<ResponseProductReviewJson>();

        response.PublishedAt = product.ReviewPublishedAt!.Value;
        response.HasText = string.IsNullOrEmpty(product.ReviewContent) == false;
        response.YoutubeUrl = product.YoutubeUrl;

        return response;
    }

    private static T ToSummaryResponse<T>(this Product product) where T : ResponseProductSummaryJson, new() => new()
    {
        Id = product.Id,
        Sku = product.Sku,
        Name = product.Name,
        Slug = product.Slug,
        Brand = product.Brand,
        Model = product.Model,
        Series = product.Series,
        Status = (CommunicationEnums.CatalogStatus)product.Status,
        IsActive = product.IsActive,
        ProductType = (CommunicationEnums.ProductType)product.ProductType,
        Platforms = product.Platforms.ToFlagList<DomainEnums.Platform, CommunicationEnums.Platform>(),
        TargetLevel = (CommunicationEnums.TargetLevel?)product.TargetLevel,
        ImageUrl = product.ResolveImageUrls().FirstOrDefault()
    };

    /// <param name="standaloneProducts">
    /// Produto avulso de cada componente que também é vendido sozinho, para o front
    /// linkar a página dele.
    /// </param>
    public static ResponseProductJson ToResponse(
        this Product product,
        List<Compatibility> compatibilities,
        IReadOnlyDictionary<Guid, ProductLinkDto> standaloneProducts) => new()
    {
        Id = product.Id,
        Sku = product.Sku,
        Name = product.Name,
        Slug = product.Slug,
        Brand = product.Brand,
        Model = product.Model,
        Series = product.Series,
        Status = (CommunicationEnums.CatalogStatus)product.Status,
        IsActive = product.IsActive,
        ProductType = (CommunicationEnums.ProductType)product.ProductType,
        Platforms = product.Platforms.ToFlagList<DomainEnums.Platform, CommunicationEnums.Platform>(),
        Url = product.Url,
        MainImageUrl = product.ResolveImageUrls().FirstOrDefault(),
        ImageUrls = product.ResolveImageUrls(),
        WeightKg = product.WeightKg,
        Connections = product.Connection.ToFlagList<DomainEnums.ConnectionType, CommunicationEnums.ConnectionType>(),
        TargetLevel = (CommunicationEnums.TargetLevel?)product.TargetLevel,
        LevelNotes = product.LevelNotes,
        Notes = product.Notes,
        ReviewContent = product.ReviewContent,
        YoutubeUrl = product.YoutubeUrl,
        Components = product.OrderedComponents()
            .Select(productComponent => productComponent.ToResponse(compatibilities, standaloneProducts))
            .ToList()
    };

    /// <summary>
    /// Produto dentro de uma comparação, com a ficha dos componentes e sem as compatibilidades.
    /// Os componentes precisam estar carregados.
    /// </summary>
    internal static ResponseComparisonProductJson ToComparisonResponse(
        this Product product, IReadOnlyDictionary<Guid, ProductLinkDto> standaloneProducts)
    {
        var response = product.ToSummaryResponse<ResponseComparisonProductJson>();

        response.WeightKg = product.WeightKg;
        response.Connections = product.Connection.ToFlagList<DomainEnums.ConnectionType, CommunicationEnums.ConnectionType>();
        response.LevelNotes = product.LevelNotes;
        response.Components = product.OrderedComponents()
            .Select(productComponent => productComponent.ToResponse([], standaloneProducts))
            .ToList();

        return response;
    }

    private static ResponseProductComponentJson ToResponse(
        this ProductComponent productComponent,
        List<Compatibility> compatibilities,
        IReadOnlyDictionary<Guid, ProductLinkDto> standaloneProducts)
    {
        var response = productComponent.Component.ToComponentResponse<ResponseProductComponentJson>(compatibilities, standaloneProducts);
        response.Quantity = productComponent.Quantity;

        return response;
    }

    /// <summary>
    /// Dados da peça (ficha do tipo, imagens e compatibilidades em que ela aparece). Usado no
    /// componente dentro do produto e no detalhe do componente.
    /// </summary>
    internal static T ToComponentResponse<T>(
        this Component component,
        List<Compatibility> compatibilities,
        IReadOnlyDictionary<Guid, ProductLinkDto> standaloneProducts) where T : ResponseComponentJson, new()
    {
        var response = new T
        {
            Id = component.Id,
            ProductId = standaloneProducts.GetValueOrDefault(component.Id)?.Id,
            ProductSlug = standaloneProducts.GetValueOrDefault(component.Id)?.Slug,
            Sku = component.Sku,
            ComponentType = (CommunicationEnums.ComponentType)component.ComponentType,
            Brand = component.Brand,
            Model = component.Model,
            Series = component.Series,
            Status = (CommunicationEnums.CatalogStatus)component.Status,
            WeightKg = component.WeightKg,
            Connections = component.Connection.ToFlagList<DomainEnums.ConnectionType, CommunicationEnums.ConnectionType>(),
            Notes = component.Notes,
            MainImageUrl = component.ImageUrls.FirstOrDefault(),
            ImageUrls = [.. component.ImageUrls],
            Compatibilities = compatibilities
                .Where(compatibility => compatibility.SourceId == component.Id || compatibility.TargetId == component.Id)
                .OrderBy(compatibility => compatibility.CompatibilityType)
                .ThenBy(compatibility => compatibility.Target.Brand)
                .ThenBy(compatibility => compatibility.Target.Model)
                .Select(compatibility => compatibility.ToResponse(standaloneProducts))
                .ToList()
        };

        switch (component)
        {
            case WheelBase wheelBase:
                response.WheelBase = new ResponseWheelBaseDetailsJson
                {
                    DriveType = (CommunicationEnums.WheelBaseDriveType)wheelBase.DriveType,
                    PeakTorqueNm = wheelBase.PeakTorqueNm,
                    HoldingTorqueNm = wheelBase.HoldingTorqueNm,
                    MaxRotationDeg = wheelBase.MaxRotationDeg,
                    QuickReleaseStandard = wheelBase.QuickReleaseStandard,
                    IntegratedSteeringWheel = wheelBase.IntegratedSteeringWheel,
                    PowerSupplyIncluded = wheelBase.PowerSupplyIncluded,
                    Cooling = (CommunicationEnums.CoolingType?)wheelBase.Cooling,
                    MountTypes = wheelBase.MountTypes.ToFlagList<DomainEnums.MountType, CommunicationEnums.MountType>(),
                    HasDisplay = wheelBase.HasDisplay
                };
                break;

            case SteeringWheel steeringWheel:
                response.SteeringWheel = new ResponseSteeringWheelDetailsJson
                {
                    ItemType = (CommunicationEnums.SteeringWheelItemType)steeringWheel.ItemType,
                    Shape = (CommunicationEnums.SteeringWheelShape?)steeringWheel.Shape,
                    GripMaterial = (CommunicationEnums.GripMaterial?)steeringWheel.GripMaterial,
                    ButtonCount = steeringWheel.ButtonCount,
                    EncoderCount = steeringWheel.EncoderCount,
                    MultiPositionSwitchCount = steeringWheel.MultiPositionSwitchCount,
                    HasFunkySwitch = steeringWheel.HasFunkySwitch,
                    HasShiftPaddles = steeringWheel.HasShiftPaddles,
                    ShiftPaddleSensor = (CommunicationEnums.PaddleSensor?)steeringWheel.ShiftPaddleSensor,
                    HasClutchPaddles = steeringWheel.HasClutchPaddles,
                    HasDisplay = steeringWheel.HasDisplay,
                    HasRevLights = steeringWheel.HasRevLights,
                    QuickReleaseStandard = steeringWheel.QuickReleaseStandard,
                    DiameterMm = steeringWheel.DiameterMm
                };
                break;

            case Pedal pedal:
                response.Pedal = new ResponsePedalDetailsJson
                {
                    Composition = (CommunicationEnums.PedalComposition)pedal.Composition,
                    ThrottleSensor = (CommunicationEnums.PedalSensor?)pedal.ThrottleSensor,
                    BrakeSensor = (CommunicationEnums.PedalSensor?)pedal.BrakeSensor,
                    ClutchSensor = (CommunicationEnums.PedalSensor?)pedal.ClutchSensor,
                    BrakeMaxForceKg = pedal.BrakeMaxForceKg,
                    LoadCellCapacityKg = pedal.LoadCellCapacityKg,
                    AdjustableTravel = pedal.AdjustableTravel,
                    AdjustableStiffness = pedal.AdjustableStiffness,
                    HasVibration = pedal.HasVibration,
                    Invertible = pedal.Invertible,
                    HasBasePlate = pedal.HasBasePlate
                };
                break;

            case Shifter shifter:
                response.Shifter = new ResponseShifterDetailsJson
                {
                    ShifterType = (CommunicationEnums.ShifterType)shifter.ShifterType,
                    HPatternGears = shifter.HPatternGears,
                    SensorType = (CommunicationEnums.ShifterSensor?)shifter.SensorType,
                    Mechanism = (CommunicationEnums.ShifterMechanism?)shifter.Mechanism,
                    CombinedWith = shifter.CombinedWith?.ToReference(standaloneProducts)
                };
                break;

            case Handbrake handbrake:
                response.Handbrake = new ResponseHandbrakeDetailsJson
                {
                    SensorType = (CommunicationEnums.HandbrakeSensor?)handbrake.SensorType,
                    Orientation = (CommunicationEnums.HandbrakeOrientation?)handbrake.Orientation,
                    MaxForceKg = handbrake.MaxForceKg,
                    AdjustableTension = handbrake.AdjustableTension,
                    CombinedWith = handbrake.CombinedWith?.ToReference(standaloneProducts)
                };
                break;

            case Accessory accessory:
                response.Accessory = new ResponseAccessoryDetailsJson
                {
                    AccessoryType = (CommunicationEnums.AccessoryType)accessory.AccessoryType
                };
                break;

            case Cockpit cockpit:
                response.Cockpit = new ResponseCockpitDetailsJson
                {
                    CockpitType = (CommunicationEnums.CockpitType?)cockpit.CockpitType,
                    Foldable = cockpit.Foldable,
                    FrameMaterial = (CommunicationEnums.FrameMaterial?)cockpit.FrameMaterial,
                    ProfileSize = cockpit.ProfileSize,
                    MaxTorqueNm = cockpit.MaxTorqueNm,
                    WheelBaseMounts = cockpit.WheelBaseMounts.ToFlagList<DomainEnums.MountType, CommunicationEnums.MountType>(),
                    SeatIncluded = cockpit.SeatIncluded,
                    SeatType = (CommunicationEnums.SeatType?)cockpit.SeatType,
                    IncludesShifterMount = cockpit.IncludesShifterMount,
                    IncludesMonitorMount = cockpit.IncludesMonitorMount,
                    MaxUserWeightKg = cockpit.MaxUserWeightKg,
                    LengthCm = cockpit.LengthCm,
                    WidthCm = cockpit.WidthCm,
                    HeightCm = cockpit.HeightCm
                };
                break;

            case Seat seat:
                response.Seat = new ResponseSeatDetailsJson
                {
                    SeatType = (CommunicationEnums.SeatType?)seat.SeatType,
                    CoverMaterial = seat.CoverMaterial,
                    ShellMaterial = seat.ShellMaterial,
                    MountTypes = seat.MountTypes.ToFlagList<DomainEnums.MountType, CommunicationEnums.MountType>(),
                    SlidersIncluded = seat.SlidersIncluded,
                    SeatWidthCm = seat.SeatWidthCm,
                    MaxUserWeightKg = seat.MaxUserWeightKg
                };
                break;

            case MonitorStand stand:
                response.MonitorStand = new ResponseMonitorStandDetailsJson
                {
                    MountStyle = (CommunicationEnums.MonitorMountStyle?)stand.MountStyle,
                    MonitorCount = stand.MonitorCount,
                    MaxScreenSizeInch = stand.MaxScreenSizeInch,
                    MaxLoadPerMonitorKg = stand.MaxLoadPerMonitorKg,
                    VesaPatterns = stand.VesaPatterns,
                    AdjustableHeight = stand.AdjustableHeight
                };
                break;
        }

        return response;
    }

    /// <summary>Produto que contém o componente, para o detalhe do componente. Os componentes do produto precisam estar carregados.</summary>
    internal static ResponseComponentProductJson ToComponentProductResponse(this Product product, Guid componentId) => new()
    {
        Id = product.Id,
        Sku = product.Sku,
        Name = product.Name,
        ProductType = (CommunicationEnums.ProductType)product.ProductType,
        Status = (CommunicationEnums.CatalogStatus)product.Status,
        Quantity = product.Components.FirstOrDefault(productComponent => productComponent.ComponentId == componentId)?.Quantity ?? (short)1,
        ImageUrl = product.ResolveImageUrls().FirstOrDefault()
    };

    /// <summary>Os componentes precisam estar carregados.</summary>
    internal static ResponseCompatibleProductJson ToCompatibleResponse(this Product product, List<Guid> compatibleComponentIds)
    {
        var response = product.ToSummaryResponse<ResponseCompatibleProductJson>();

        response.ComponentIds = product.Components
            .Select(productComponent => productComponent.ComponentId)
            .Where(compatibleComponentIds.Contains)
            .ToList();

        return response;
    }

    private static ResponseCompatibilityJson ToResponse(this Compatibility compatibility, IReadOnlyDictionary<Guid, ProductLinkDto> standaloneProducts) => new()
    {
        Id = compatibility.Id,
        CompatibilityType = (CommunicationEnums.CompatibilityType)compatibility.CompatibilityType,
        ConnectionMode = (CommunicationEnums.ConnectionMode)compatibility.ConnectionMode,
        Source = compatibility.Source.ToReference(standaloneProducts),
        Target = compatibility.Target.ToReference(standaloneProducts),
        Required = compatibility.Required?.ToReference(standaloneProducts),
        Platforms = compatibility.Platforms.ToFlagList<DomainEnums.Platform, CommunicationEnums.Platform>(),
        Notes = compatibility.Notes,
        SourceReference = compatibility.SourceReference
    };

    private static ResponseComponentReferenceJson ToReference(this Component component, IReadOnlyDictionary<Guid, ProductLinkDto> standaloneProducts) => new()
    {
        Id = component.Id,
        Sku = component.Sku,
        ComponentType = (CommunicationEnums.ComponentType)component.ComponentType,
        Brand = component.Brand,
        Model = component.Model,
        Series = component.Series,
        MainImageUrl = component.ImageUrls.FirstOrDefault(),
        ProductId = standaloneProducts.GetValueOrDefault(component.Id)?.Id,
        ProductSlug = standaloneProducts.GetValueOrDefault(component.Id)?.Slug
    };

    /// <summary>
    /// Imagens que representam o produto: as próprias; se não tiver, as do componente, quando é
    /// um só (produto avulso); num kit sem imagem própria, a principal de cada componente.
    /// Os componentes precisam estar carregados.
    /// </summary>
    private static List<string> ResolveImageUrls(this Product product)
    {
        if (product.ImageUrls.Count > 0)
            return [.. product.ImageUrls];

        var components = product.OrderedComponents()
            .Select(productComponent => productComponent.Component)
            .ToList();

        if (components.Count == 1)
            return [.. components[0].ImageUrls];

        return components
            .Select(component => component.ImageUrls.FirstOrDefault())
            .OfType<string>()
            .Distinct()
            .ToList();
    }

    /// <summary>Componentes na ordem usada em toda a resposta: por tipo (base, volante, pedal...) e SKU.</summary>
    private static IEnumerable<ProductComponent> OrderedComponents(this Product product)
    {
        return product.Components
            .OrderBy(productComponent => productComponent.Component.ComponentType)
            .ThenBy(productComponent => productComponent.Component.Sku);
    }

    /// <summary>
    /// No domínio, alguns enums são [Flags] (um valor só guarda várias opções, ex.: Platform).
    /// Na resposta viram uma lista, que é mais simples de consumir no front. A conversão é feita
    /// pelo nome, então os nomes precisam ser iguais nos dois enums.
    /// </summary>
    internal static List<TTarget> ToFlagList<TSource, TTarget>(this TSource flags)
        where TSource : struct, Enum
        where TTarget : struct, Enum
    {
        return Enum.GetValues<TSource>()
            .Where(flag => Convert.ToInt64(flag) != 0 && flags.HasFlag(flag))
            .Select(flag => Enum.Parse<TTarget>(flag.ToString()))
            .ToList();
    }
}
