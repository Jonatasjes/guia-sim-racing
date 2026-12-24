using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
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

        var price = request.ToSnapshot(listingId, soldBy, latest);

        await _writeRepository.AddPrice(price);
        await _unitOfWork.Commit();

        return price.ToResponse();
    }

    /// <summary>Obrigatório em marketplace. Em loja própria não é guardado.</summary>
    private async Task<string?> GetSoldBy(Guid sellerId, string? soldBy)
    {
        var seller = await _sellerRepository.GetById(sellerId);

        if (seller is not { Type: SellerType.Marketplace })
            return null;

        return seller.GetSoldBy(soldBy, await _readRepository.GetSoldByCounts(sellerId))
            ?? throw new ErrorOnValidationException([string.Format(ResourceMessagesException.PRICE_SOLD_BY_REQUIRED, seller.Name)]);
    }
}
