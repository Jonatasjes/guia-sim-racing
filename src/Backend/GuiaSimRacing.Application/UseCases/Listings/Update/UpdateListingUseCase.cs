using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Seller;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Listings.Update;

/// <summary>Substitui os dados do anúncio. O produto e o histórico de preços não mudam.</summary>
public class UpdateListingUseCase : IUpdateListingUseCase
{
    private readonly IListingUpdateOnlyRepository _updateRepository;
    private readonly IListingReadOnlyRepository _readRepository;
    private readonly ISellerReadOnlyRepository _sellerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateListingUseCase(
        IListingUpdateOnlyRepository updateRepository,
        IListingReadOnlyRepository readRepository,
        ISellerReadOnlyRepository sellerRepository,
        IUnitOfWork unitOfWork)
    {
        _updateRepository = updateRepository;
        _readRepository = readRepository;
        _sellerRepository = sellerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid id, RequestListingJson request)
    {
        var listing = await _updateRepository.GetById(id)
            ?? throw new NotFoundException(ResourceMessagesException.LISTING_NOT_FOUND);

        await request.ValidateAndThrowOnFailures(listing.ProductId, _sellerRepository, _readRepository, ignoredId: id);

        listing.CopyFrom(request);

        await _unitOfWork.Commit();
    }
}
