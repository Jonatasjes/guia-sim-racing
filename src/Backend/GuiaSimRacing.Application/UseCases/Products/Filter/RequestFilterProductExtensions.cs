using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Exceptions.ExceptionsBase;
using DomainEnums = GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Application.UseCases.Products.Filter;

internal static class RequestFilterProductExtensions
{
    public static void ValidateAndThrowOnFailures(this RequestFilterProductJson request)
    {
        var result = new RequestFilterProductValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());
    }

    public static ProductFilterDto ToFilterDto(this RequestFilterProductJson request) => new()
    {
        Search = request.Search,
        ProductTypes = request.ProductTypes?.Distinct().Select(type => (DomainEnums.ProductType)type).ToList(),
        Brands = request.Brands?
            .Where(brand => string.IsNullOrWhiteSpace(brand) == false)
            .Select(brand => brand.Trim().ToLowerInvariant())
            .Distinct()
            .ToList(),
        Platforms = request.Platforms is { Count: > 0 }
            ? request.Platforms.Aggregate(DomainEnums.Platform.None, (flags, platform) => flags | Enum.Parse<DomainEnums.Platform>(platform.ToString()))
            : null,
        TargetLevels = request.TargetLevels?.Distinct().Select(level => (DomainEnums.TargetLevel)level).ToList(),
        Statuses = request.Statuses?.Distinct().Select(status => (DomainEnums.CatalogStatus)status).ToList(),
        CompatibleWithProductId = request.CompatibleWithProductId,
        MinPeakTorqueNm = request.MinPeakTorqueNm,
        MaxPeakTorqueNm = request.MaxPeakTorqueNm,
        MinLoadCellCapacityKg = request.MinLoadCellCapacityKg,
        MaxLoadCellCapacityKg = request.MaxLoadCellCapacityKg,
        HasImages = request.HasImages,
        HasReview = request.HasReview,
        HasTargetLevel = request.HasTargetLevel,
        IsActive = request.IsActive
    };
}
