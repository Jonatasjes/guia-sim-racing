using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Products.Filter;

public class FilterProductsUseCase : IFilterProductsUseCase
{
    private const int DEFAULT_PAGE_SIZE = 10;
    private const int MAX_PAGE_SIZE = 100;

    private readonly IProductReadOnlyRepository _repository;
    private readonly IListingReadOnlyRepository _listingRepository;

    public FilterProductsUseCase(IProductReadOnlyRepository repository, IListingReadOnlyRepository listingRepository)
    {
        _repository = repository;
        _listingRepository = listingRepository;
    }

    public async Task<ResponseListPaginatedJson<ResponseProductCardJson>> Execute(int page, int pageSize, RequestFilterProductJson? request, bool onlyVisible)
    {
        if (page <= 0)
            page = 1;

        if (pageSize <= 0)
            pageSize = DEFAULT_PAGE_SIZE;

        if (pageSize > MAX_PAGE_SIZE)
            pageSize = MAX_PAGE_SIZE;

        ProductFilterDto? filter = null;
        Dictionary<Guid, ProductPricing>? pricings = null;

        if (request is not null)
        {
            request.ValidateAndThrowOnFailures();

            // Um id que não existe devolveria lista vazia sem explicação; melhor avisar.
            if (request.CompatibleWithProductId is { } productId && await _repository.ExistsById(productId, onlyVisible) == false)
                throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

            filter = request.ToFilterDto();

            if (NeedsPrices(request))
            {
                // O melhor preço é calculado, não fica no banco: calcula o de todos para achar os da faixa e a ordem.
                pricings = ProductPricing.ByProduct(await _listingRepository.GetCurrent(), DateTime.UtcNow);
                filter = WithPrices(filter, request, pricings);
            }
        }

        if (onlyVisible)
            filter = (filter ?? new ProductFilterDto()) with { IsActive = true };

        var (totalCount, items) = await _repository.GetPaginated(page, pageSize, filter);

        pricings ??= ProductPricing.ByProduct(
            await _listingRepository.GetCurrent(items.Select(product => product.Id).ToList()),
            DateTime.UtcNow);

        return new ResponseListPaginatedJson<ResponseProductCardJson>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items.Select(product => product.ToCardResponse(pricings.GetValueOrDefault(product.Id))).ToList()
        };
    }

    private static bool HasPriceRange(RequestFilterProductJson request) => request.MinPrice is not null || request.MaxPrice is not null;

    private static bool NeedsPrices(RequestFilterProductJson request) =>
        HasPriceRange(request) || request.Sort == ProductSort.WithPriceFirst;

    private static ProductFilterDto WithPrices(ProductFilterDto filter, RequestFilterProductJson request, Dictionary<Guid, ProductPricing> pricings)
    {
        var ids = pricings
            .Where(product => product.Value.IsBestPriceBetween(request.MinPrice, request.MaxPrice))
            .Select(product => product.Key)
            .ToList();

        // Com faixa, só entram produtos com preço, e a ordem já fica pelo nome.
        return HasPriceRange(request) ? filter with { Ids = ids } : filter with { FirstIds = ids };
    }
}
