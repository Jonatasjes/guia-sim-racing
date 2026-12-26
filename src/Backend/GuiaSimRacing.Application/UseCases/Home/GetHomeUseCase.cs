using GuiaSimRacing.Application.UseCases.Comparisons;
using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Application.UseCases.Products;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Repositories.Comparison;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Product;

namespace GuiaSimRacing.Application.UseCases.Home;

/// <summary>Junta as seções da página inicial do site, só com o que um visitante pode ver.</summary>
public class GetHomeUseCase : IGetHomeUseCase
{
    private const int OFFERS = 8;
    private const int COMPARISONS = 4;
    private const int REVIEWS = 6;

    private readonly IProductReadOnlyRepository _productRepository;
    private readonly IListingReadOnlyRepository _listingRepository;
    private readonly IComparisonReadOnlyRepository _comparisonRepository;

    public GetHomeUseCase(
        IProductReadOnlyRepository productRepository,
        IListingReadOnlyRepository listingRepository,
        IComparisonReadOnlyRepository comparisonRepository)
    {
        _productRepository = productRepository;
        _listingRepository = listingRepository;
        _comparisonRepository = comparisonRepository;
    }

    public async Task<ResponseHomeJson> Execute()
    {
        // Uma consulta por vez: o DbContext não aceita consultas em paralelo.
        var types = await _productRepository.CountActiveByType();
        var levels = await _productRepository.CountActiveByTargetLevel();
        var offers = await GetOffers();
        var (_, comparisons) = await _comparisonRepository.GetPaginated(1, COMPARISONS, productId: null, onlyVisible: true);
        var (_, reviewed) = await _productRepository.GetReviewed(1, REVIEWS);

        return new ResponseHomeJson
        {
            ProductTypes = types
                .OrderBy(type => type.Key)
                .Select(type => new ResponseProductTypeCountJson { ProductType = (ProductType)type.Key, Count = type.Value })
                .ToList(),
            TargetLevels = levels
                .OrderBy(level => level.Key)
                .Select(level => new ResponseTargetLevelCountJson { TargetLevel = (TargetLevel)level.Key, Count = level.Value })
                .ToList(),
            Offers = offers,
            Comparisons = comparisons.Select(comparison => comparison.ToSummaryResponse()).ToList(),
            Reviews = reviewed.Select(product => product.ToReviewResponse()).ToList()
        };
    }

    private async Task<List<ResponseProductCardJson>> GetOffers()
    {
        // A situação do anúncio só existe depois do cálculo, então a escolha é feita aqui e não no banco.
        var pricings = ProductPricing.ByProduct(await _listingRepository.GetCurrent(), DateTime.UtcNow);
        var priced = pricings.Where(pair => pair.Value.Best is not null).Select(pair => pair.Key).ToList();

        var ids = (await _productRepository.GetActiveIds(priced))
            .OrderByDescending(id => pricings[id].Best!.Current.LatestPrice!.CollectedAt)
            .ThenBy(id => id)
            .Take(OFFERS)
            .ToList();

        var (_, products) = await _productRepository.GetPaginated(1, OFFERS, new ProductFilterDto { Ids = ids });

        return products
            .OrderBy(product => ids.IndexOf(product.Id))
            .Select(product => product.ToCardResponse(pricings[product.Id]))
            .ToList();
    }
}
