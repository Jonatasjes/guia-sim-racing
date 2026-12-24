using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Listings.AddPrice;

/// <summary>Acrescenta um preço ao histórico do anúncio.</summary>
public class AddListingPriceUseCase : IAddListingPriceUseCase
{
    private readonly IListingWriteOnlyRepository _writeRepository;
    private readonly IListingUpdateOnlyRepository _updateRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddListingPriceUseCase(
        IListingWriteOnlyRepository writeRepository,
        IListingUpdateOnlyRepository updateRepository,
        IUnitOfWork unitOfWork)
    {
        _writeRepository = writeRepository;
        _updateRepository = updateRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponsePriceJson> Execute(Guid listingId, RequestPriceJson request)
    {
        var result = new RequestPriceValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());

        if (await _updateRepository.GetById(listingId) is null)
            throw new NotFoundException(ResourceMessagesException.LISTING_NOT_FOUND);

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

            // O mesmo preço já conferido não volta a ser suspeito a cada coleta.
            IsConfirmed = latest is { IsConfirmed: true } && latest.CashPrice == request.CashPrice
        };

        await _writeRepository.AddPrice(price);
        await _unitOfWork.Commit();

        return price.ToResponse();
    }
}
