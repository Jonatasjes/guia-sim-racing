using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using CommunicationEnums = GuiaSimRacing.Communication.Enums;
using DomainEnums = GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Application.UseCases.Products;

internal static class ProductExtensions
{
    public static ResponseProductSummaryJson ToSummaryResponse(this Product product) => new()
    {
        Id = product.Id,
        Sku = product.Sku,
        Name = product.Name,
        Brand = product.Brand,
        Model = product.Model,
        Series = product.Series,
        Status = (CommunicationEnums.CatalogStatus)product.Status,
        ProductType = (CommunicationEnums.ProductType)product.ProductType,
        Platforms = product.Platforms.ToPlatformList(),
        TargetLevel = (CommunicationEnums.TargetLevel?)product.TargetLevel,
        ImageUrl = product.ImageUrl
    };

    /// <summary>
    /// No domínio, Platform é [Flags] (um valor só guarda todas as plataformas).
    /// Na resposta vira uma lista, que é mais simples de consumir no front.
    /// </summary>
    private static List<CommunicationEnums.Platform> ToPlatformList(this DomainEnums.Platform platforms)
    {
        return Enum.GetValues<DomainEnums.Platform>()
            .Where(platform => platform != DomainEnums.Platform.None && platforms.HasFlag(platform))
            .Select(platform => Enum.Parse<CommunicationEnums.Platform>(platform.ToString()))
            .ToList();
    }
}
