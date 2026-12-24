using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Enums;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Seller;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Listings.AddPrice;

/// <summary>Acrescenta um preço ao histórico do anúncio.</summary>
public class AddListingPriceUseCase : IAddListingPriceUseCase
{
    private readonly IListingWriteOnlyRepository _writeRepository;
    private readonly IListingUpdateOnlyRepository _updateRepository;
    private readonly IListingReadOnlyRepository _readRepository;
    private readonly ISellerUpdateOnlyRepository _sellerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddListingPriceUseCase(
        IListingWriteOnlyRepository writeRepository,
        IListingUpdateOnlyRepository updateRepository,
        IListingReadOnlyRepository readRepository,
        ISellerUpdateOnlyRepository sellerRepository,
        IUnitOfWork unitOfWork)
    {
        _writeRepository = writeRepository;
        _updateRepository = updateRepository;
        _readRepository = readRepository;
        _sellerRepository = sellerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponsePriceJson> Execute(Guid listingId, RequestPriceJson request)
    {
        var result = new RequestPriceValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());

        var listing = await _updateRepository.GetById(listingId)
            ?? throw new NotFoundException(ResourceMessagesException.LISTING_NOT_FOUND);

        var soldBy = await GetSoldBy(listing.SellerId, request.SoldBy);

        var latest = await _updateRepository.GetLatestPrice(listingId);

        var price = new PriceSnapshot
        {
            ListingId = listingId,
            CollectedAt = request.CollectedAt?.UtcDateTime ?? DateTime.UtcNow,
            CashPrice = request.CashPrice,
            InstallmentPrice = request.InstallmentPrice,
            InstallmentCount = request.InstallmentCount,
            ShippingPrice = request.ShippingPrice,
            InStock = request.InStock,

            SoldBy = soldBy,

            // O mesmo preço já conferido não volta a ser suspeito a cada coleta. Se mudar o vendedor, precisa
            // conferir de novo.
            IsConfirmed = latest is { IsConfirmed: true } &&
                latest.CashPrice == request.CashPrice &&
                string.Equals(latest.SoldBy, soldBy, StringComparison.OrdinalIgnoreCase)
        };

        await _writeRepository.AddPrice(price);
        await _unitOfWork.Commit();

        return price.ToResponse();
    }

    /// <summary>Obrigatório em marketplace. Em loja própria quem vende é a loja, então não é guardado. Um nome
    /// já usado mantém a mesma grafia, para "loja xyz" e "Loja XYZ" não virarem dois vendedores.</summary>
    private async Task<string?> GetSoldBy(Guid sellerId, string? soldBy)
    {
        var seller = await _sellerRepository.GetById(sellerId);

        if (seller is not { Type: SellerType.Marketplace })
            return null;

        if (string.IsNullOrWhiteSpace(soldBy))
            throw new ErrorOnValidationException([string.Format(ResourceMessagesException.PRICE_SOLD_BY_REQUIRED, seller.Name)]);

        var name = soldBy.Trim();

        if (string.Equals(name, seller.Name, StringComparison.OrdinalIgnoreCase))
            return seller.Name;

        var known = (await _readRepository.GetSoldByCounts(sellerId))
            .Where(pair => string.Equals(pair.Key, name, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(pair => pair.Value)
            .Select(pair => pair.Key)
            .FirstOrDefault();

        return known ?? name;
    }
}
