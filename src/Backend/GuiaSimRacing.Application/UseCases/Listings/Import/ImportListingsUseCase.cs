using GuiaSimRacing.Application.UseCases.Listings.AddPrice;
using GuiaSimRacing.Communication.Enums;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Links;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Domain.Repositories.Seller;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Listings.Import;

/// <summary>
/// Lança de uma vez os preços de um produto em várias lojas, criando os anúncios que faltam. Grava tudo ou
/// nada, e não mexe nos anúncios que não vieram.
/// </summary>
public class ImportListingsUseCase : IImportListingsUseCase
{
    public const int MAX_ROWS = 200;

    private readonly IListingWriteOnlyRepository _writeRepository;
    private readonly IListingReadOnlyRepository _readRepository;
    private readonly IListingUpdateOnlyRepository _updateRepository;
    private readonly IProductReadOnlyRepository _productRepository;
    private readonly ISellerReadOnlyRepository _sellerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ImportListingsUseCase(
        IListingWriteOnlyRepository writeRepository,
        IListingReadOnlyRepository readRepository,
        IListingUpdateOnlyRepository updateRepository,
        IProductReadOnlyRepository productRepository,
        ISellerReadOnlyRepository sellerRepository,
        IUnitOfWork unitOfWork)
    {
        _writeRepository = writeRepository;
        _readRepository = readRepository;
        _updateRepository = updateRepository;
        _productRepository = productRepository;
        _sellerRepository = sellerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ResponseImportedListingJson>> Execute(Guid productId, RequestImportListingsJson request)
    {
        if (request.Rows.Count is 0 or > MAX_ROWS)
            throw new ErrorOnValidationException([string.Format(ResourceMessagesException.LISTING_IMPORT_ROWS_INVALID, MAX_ROWS)]);

        if (await _productRepository.ExistsById(productId) == false)
            throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        var current = (await _readRepository.GetCurrent(productId)).ToDictionary(item => item.Listing.Id);
        var plans = await GetPlans(request.Rows, current);

        if (request.DryRun)
            return plans.Select(plan => plan.Response).ToList();

        var errors = plans
            .SelectMany(plan => plan.Response.Errors.Select(error =>
                string.Format(ResourceMessagesException.LISTING_IMPORT_LINE_ERROR, plan.Row.Line, error)))
            .ToList();

        if (errors.Count > 0)
            throw new ErrorOnValidationException(errors);

        foreach (var plan in plans)
            await Save(productId, plan, current);

        await _unitOfWork.Commit();

        return plans.Select(plan => plan.Response).ToList();
    }

    /// <summary>Uma linha já conferida. ListingId e Seller só valem quando ela não tem erro.</summary>
    private sealed record Plan(RequestImportListingJson Row, ResponseImportedListingJson Response, Seller? Seller, Guid? ListingId);

    private async Task<List<Plan>> GetPlans(List<RequestImportListingJson> rows, Dictionary<Guid, CurrentListingDto> current)
    {
        var sellers = await _sellerRepository.GetAll();
        var knownNames = new Dictionary<Guid, Dictionary<string, int>>();

        var candidates = current.Values
            .Select(item => new ListingCandidate(
                item.Listing.Id, item.Listing.SellerId, new ListingLink(item.Listing.Url), item.LatestPrice?.SoldBy, item.LatestPrice is not null))
            .ToList();

        // Quem já ocupou cada anúncio, para duas linhas não lançarem preço no mesmo.
        var used = new Dictionary<Guid, Plan>();
        var plans = new List<Plan>();

        foreach (var row in rows)
        {
            var response = new ResponseImportedListingJson { Line = row.Line, Status = ImportedListingStatus.Invalid };

            Plan Invalid(params IEnumerable<string> errors)
            {
                response.Errors.AddRange(errors.Distinct());
                return new Plan(row, response, null, null);
            }

            var errors = new RequestListingValidator().Validate(ToListingRequest(row, Guid.Empty)).Errors
                .Concat(new RequestPriceValidator().Validate(ToPriceRequest(row)).Errors)
                .Select(error => error.ErrorMessage)
                .ToList();

            if (errors.Count > 0)
            {
                plans.Add(Invalid(errors));
                continue;
            }

            if (string.IsNullOrWhiteSpace(row.Store))
            {
                plans.Add(Invalid(ResourceMessagesException.LISTING_IMPORT_STORE_REQUIRED));
                continue;
            }

            var store = row.Store.Trim();
            var seller = sellers.FirstOrDefault(item => string.Equals(item.Name, store, StringComparison.OrdinalIgnoreCase));

            if (seller is null)
            {
                plans.Add(Invalid(string.Format(ResourceMessagesException.LISTING_IMPORT_STORE_NOT_FOUND, store)));
                continue;
            }

            response.SellerName = seller.Name;

            if (seller.IsActive == false)
            {
                plans.Add(Invalid(string.Format(ResourceMessagesException.LISTING_IMPORT_SELLER_INACTIVE, seller.Name)));
                continue;
            }

            if (knownNames.TryGetValue(seller.Id, out var known) == false)
                knownNames[seller.Id] = known = await _readRepository.GetSoldByCounts(seller.Id);

            var soldBy = seller.GetSoldBy(row.SoldBy, known);

            if (soldBy is null && seller.Type == Domain.Enums.SellerType.Marketplace)
            {
                plans.Add(Invalid(string.Format(ResourceMessagesException.PRICE_SOLD_BY_REQUIRED, seller.Name)));
                continue;
            }

            // Um nome novo repetido na planilha também mantém a grafia da primeira linha.
            if (soldBy is not null)
                known.TryAdd(soldBy, 0);

            response.SoldBy = soldBy;

            var link = new ListingLink(row.Url);
            var match = ListingMatcher.Find(candidates, seller.Id, link, soldBy);

            if (match is not null && used.TryGetValue(match.Id, out var other))
            {
                var message = other.Response.SoldBy == soldBy
                    ? ResourceMessagesException.LISTING_IMPORT_REPEATED
                    : ResourceMessagesException.LISTING_IMPORT_SHARED_PAGE;

                plans.Add(Invalid(string.Format(message, other.Row.Line)));
                continue;
            }

            response.Status = match is null ? ImportedListingStatus.New : ImportedListingStatus.Existing;
            response.IsInactive = match is not null && current[match.Id].Listing.IsActive == false;

            var plan = new Plan(row, response, seller, match?.Id);
            var candidate = new ListingCandidate(match?.Id ?? Guid.CreateVersion7(), seller.Id, link, soldBy, HasPrice: true);

            // A partir daqui, o anúncio conta com o vendedor e o link desta linha. Num anúncio novo, o id só
            // serve para comparar com as próximas.
            candidates.RemoveAll(item => item.Id == candidate.Id);
            candidates.Add(candidate);
            used[candidate.Id] = plan;
            plans.Add(plan);
        }

        return plans;
    }

    private async Task Save(Guid productId, Plan plan, Dictionary<Guid, CurrentListingDto> current)
    {
        Guid listingId;

        if (plan.ListingId is null)
        {
            var listing = new Listing { ProductId = productId };
            listing.CopyFrom(ToListingRequest(plan.Row, plan.Seller!.Id));

            await _writeRepository.Add(listing);
            listingId = listing.Id;
        }
        else
        {
            listingId = plan.ListingId.Value;

            if (string.IsNullOrWhiteSpace(plan.Row.AffiliateUrl) == false)
            {
                var listing = await _updateRepository.GetById(listingId)
                    ?? throw new NotFoundException(ResourceMessagesException.LISTING_NOT_FOUND);

                listing.AffiliateUrl = plan.Row.AffiliateUrl.Trim();
            }
        }

        var latest = current.GetValueOrDefault(listingId)?.LatestPrice;

        await _writeRepository.AddPrice(ToPriceRequest(plan.Row).ToSnapshot(listingId, plan.Response.SoldBy, latest));
    }

    private static RequestListingJson ToListingRequest(RequestImportListingJson row, Guid sellerId) => new()
    {
        SellerId = sellerId,
        Url = row.Url,
        AffiliateUrl = row.AffiliateUrl
    };

    private static RequestPriceJson ToPriceRequest(RequestImportListingJson row) => new()
    {
        CashPrice = row.CashPrice,
        InstallmentPrice = row.InstallmentPrice,
        InstallmentCount = row.InstallmentCount,
        SoldBy = row.SoldBy
    };
}
