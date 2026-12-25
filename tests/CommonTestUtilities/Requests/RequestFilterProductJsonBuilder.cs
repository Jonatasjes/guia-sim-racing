using Bogus;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;

namespace CommonTestUtilities.Requests;

public class RequestFilterProductJsonBuilder
{
    public static RequestFilterProductJson Build()
    {
        return new Faker<RequestFilterProductJson>()
            .RuleFor(request => request.Search, f => f.Commerce.ProductName())
            .RuleFor(request => request.ProductTypes, f => [f.PickRandom<ProductType>()])
            .RuleFor(request => request.Brands, f => [f.Company.CompanyName()])
            .RuleFor(request => request.Platforms, f => [f.PickRandom<Platform>()])
            .RuleFor(request => request.TargetLevels, f => [f.PickRandom<TargetLevel>()])
            .RuleFor(request => request.Statuses, f => [f.PickRandom<CatalogStatus>()])
            .RuleFor(request => request.CompatibleWithProductId, _ => Guid.NewGuid())
            .RuleFor(request => request.MinPeakTorqueNm, f => f.Random.Decimal(1, 10))
            .RuleFor(request => request.MaxPeakTorqueNm, f => f.Random.Decimal(10, 30))
            .RuleFor(request => request.MinLoadCellCapacityKg, f => f.Random.Decimal(10, 50))
            .RuleFor(request => request.MaxLoadCellCapacityKg, f => f.Random.Decimal(50, 200))
            .RuleFor(request => request.MinPrice, f => f.Random.Decimal(100, 1000))
            .RuleFor(request => request.MaxPrice, f => f.Random.Decimal(1000, 9000))
            .RuleFor(request => request.Sort, f => f.PickRandom<ProductSort>());
    }
}
