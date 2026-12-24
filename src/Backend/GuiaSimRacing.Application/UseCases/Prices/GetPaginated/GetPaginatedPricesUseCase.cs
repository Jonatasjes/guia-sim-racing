using GuiaSimRacing.Application.UseCases.Products.Filter;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;
using DomainEnums = GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Application.UseCases.Prices.GetPaginated;

/// <summary>Visão geral de preços: os produtos com melhor preço, média e avisos.</summary>
public class GetPaginatedPricesUseCase : IGetPaginatedPricesUseCase
{
    private const int DEFAULT_PAGE_SIZE = 10;
    private const int MAX_PAGE_SIZE = 100;

    private readonly IListingReadOnlyRepository _listingRepository;
    private readonly IProductReadOnlyRepository _productRepository;

    public GetPaginatedPricesUseCase(IListingReadOnlyRepository listingRepository, IProductReadOnlyRepository productRepository)
    {
        _listingRepository = listingRepository;
        _productRepository = productRepository;
    }

    public async Task<ResponseListPaginatedJson<ResponseProductPricingJson>> Execute(int page, int pageSize, RequestFilterPricesJson request)
    {
        if (request.Search?.Length > RequestFilterProductValidator.SEARCH_MAX_LENGTH)
            throw new ErrorOnValidationException([ResourceMessagesException.FILTER_SEARCH_MAX_LENGTH]);

        if (page <= 0)
            page = 1;

        if (pageSize <= 0)
            pageSize = DEFAULT_PAGE_SIZE;

        if (pageSize > MAX_PAGE_SIZE)
            pageSize = MAX_PAGE_SIZE;

        var pricings = ProductPricing.ByProduct(await _listingRepository.GetCurrent(), DateTime.UtcNow);
        var (totalCount, items) = await _productRepository.GetPaginated(page, pageSize, ToProductFilter(request, pricings));

        return new ResponseListPaginatedJson<ResponseProductPricingJson>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items
                .Select(product => product.ToPricingResponse<ResponseProductPricingJson>(pricings.GetValueOrDefault(product.Id)))
                .ToList()
        };
    }

    /// <summary>
    /// Os filtros de preço viram listas de ids, porque a situação dos anúncios só existe depois do
    /// cálculo. A busca, o tipo e a paginação continuam no banco.
    /// </summary>
    private static ProductFilterDto ToProductFilter(RequestFilterPricesJson request, Dictionary<Guid, ProductPricing> pricings)
    {
        var included = new List<Func<ProductPricing, bool>>();
        var excluded = new List<Func<ProductPricing, bool>>();

        if (request.HasPrice is { } hasPrice)
            (hasPrice ? included : excluded).Add(pricing => pricing.Best is not null);

        if (request.HasOutdated is { } hasOutdated)
            (hasOutdated ? included : excluded).Add(pricing => pricing.OutdatedCount > 0);

        if (request.HasSuspicious is { } hasSuspicious)
            (hasSuspicious ? included : excluded).Add(pricing => pricing.SuspiciousCount > 0);

        if (request.SellerId is { } sellerId)
        {
            included.Add(pricing => pricing.Listings.Any(listing =>
                listing.Current.Seller.Id == sellerId && listing.Status != ListingStatus.Inactive));
        }

        return new ProductFilterDto
        {
            Search = request.Search,
            IsActive = request.IsActive,
            ProductTypes = request.ProductType is { } productType ? [(DomainEnums.ProductType)productType] : null,
            Ids = included.Count == 0
                ? null
                : pricings.Where(pair => included.All(matches => matches(pair.Value))).Select(pair => pair.Key).ToList(),
            ExcludedIds = excluded.Count == 0
                ? null
                : pricings.Where(pair => excluded.Any(matches => matches(pair.Value))).Select(pair => pair.Key).ToList()
        };
    }
}
