using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Application.UseCases.Products;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Compatibility;
using GuiaSimRacing.Domain.Repositories.Listing;
using CommunicationEnums = GuiaSimRacing.Communication.Enums;
using DomainEnums = GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Application.UseCases.Setups;

/// <summary>Monta a resposta dos setups com o preço atual de cada produto e, para o admin, os avisos.</summary>
public class SetupResponseBuilder
{
    private readonly IListingReadOnlyRepository _listingRepository;
    private readonly ICompatibilityReadOnlyRepository _compatibilityRepository;

    public SetupResponseBuilder(IListingReadOnlyRepository listingRepository, ICompatibilityReadOnlyRepository compatibilityRepository)
    {
        _listingRepository = listingRepository;
        _compatibilityRepository = compatibilityRepository;
    }

    /// <param name="withIssues">true no admin; o site não recebe os avisos.</param>
    public async Task<List<T>> Build<T>(List<Setup> setups, bool withIssues) where T : ResponseSetupSummaryJson, new()
    {
        var products = setups.SelectMany(setup => setup.Products).Select(setupProduct => setupProduct.Product).ToList();
        var productIds = products.Select(product => product.Id).Distinct().ToList();
        var pricings = ProductPricing.ByProduct(await _listingRepository.GetCurrent(productIds), DateTime.UtcNow);

        List<Compatibility> compatibilities = [];

        if (withIssues)
        {
            var componentIds = products
                .SelectMany(product => product.Components)
                .Select(productComponent => productComponent.ComponentId)
                .Distinct()
                .ToList();

            compatibilities = await _compatibilityRepository.GetByComponentIds(componentIds);
        }

        var pricedIds = pricings.Where(pricing => pricing.Value.Best is not null).Select(pricing => pricing.Key).ToHashSet();

        return setups
            .Select(setup =>
            {
                var response = ToResponse<T>(setup, pricings);

                if (withIssues)
                    response.Issues = SetupChecker.Check(setup, compatibilities, pricedIds);

                return response;
            })
            .ToList();
    }

    public async Task<ResponseSetupJson> Build(Setup setup, bool withIssues)
    {
        var response = (await Build<ResponseSetupJson>([setup], withIssues)).Single();
        response.Content = setup.Content;

        return response;
    }

    private static T ToResponse<T>(Setup setup, Dictionary<Guid, ProductPricing> pricings) where T : ResponseSetupSummaryJson, new()
    {
        var items = setup.Products
            .OrderBy(setupProduct => setupProduct.DisplayOrder)
            .Select(setupProduct => (
                setupProduct.IsOptional,
                setupProduct.Note,
                Product: setupProduct.Product.ToCardResponse(pricings.GetValueOrDefault(setupProduct.ProductId))))
            .ToList();
        var products = items.Where(item => item.IsOptional == false).Select(item => item.Product).ToList();

        return new T
        {
            Id = setup.Id,
            Slug = setup.Slug,
            Title = setup.Title,
            Summary = setup.Summary,
            Status = (CommunicationEnums.SetupStatus)setup.Status,
            Platforms = setup.Platforms.ToFlagList<DomainEnums.Platform, CommunicationEnums.Platform>(),
            IsPending = setup.IsComplete() == false,
            TotalPrice = products.Count > 0 && products.All(product => product.BestPrice is not null)
                ? products.Sum(product => product.BestPrice!.CashPrice)
                : null,
            UpdatedAt = setup.UpdatedAt,
            Products = products,
            Options = items
                .Where(item => item.IsOptional)
                .Select(item => new ResponseSetupOptionJson { Product = item.Product, Note = item.Note })
                .ToList()
        };
    }
}
