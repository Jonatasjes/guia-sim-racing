using GuiaSimRacing.Application.UseCases.Prices;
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

        if (request is not null)
        {
            request.ValidateAndThrowOnFailures();

            // Um id que não existe devolveria lista vazia sem explicação; melhor avisar.
            if (request.CompatibleWithProductId is { } productId && await _repository.ExistsById(productId, onlyVisible) == false)
                throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

            filter = request.ToFilterDto();
        }

        if (onlyVisible)
            filter = (filter ?? new ProductFilterDto()) with { IsActive = true };

        var (totalCount, items) = await _repository.GetPaginated(page, pageSize, filter);
        var listings = await _listingRepository.GetCurrent(items.Select(product => product.Id).ToList());
        var pricings = ProductPricing.ByProduct(listings, DateTime.UtcNow);

        return new ResponseListPaginatedJson<ResponseProductCardJson>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items.Select(product => product.ToCardResponse(pricings.GetValueOrDefault(product.Id))).ToList()
        };
    }
}
