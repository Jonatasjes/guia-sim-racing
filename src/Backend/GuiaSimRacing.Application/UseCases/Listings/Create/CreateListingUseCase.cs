using GuiaSimRacing.Application.UseCases.Prices;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Domain.Repositories.Seller;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Listings.Create;

/// <summary>Cadastra um anúncio do produto numa loja, ainda sem preço.</summary>
public class CreateListingUseCase : ICreateListingUseCase
{
    private readonly IListingWriteOnlyRepository _writeRepository;
    private readonly IListingReadOnlyRepository _readRepository;
    private readonly IProductReadOnlyRepository _productRepository;
    private readonly ISellerReadOnlyRepository _sellerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateListingUseCase(
        IListingWriteOnlyRepository writeRepository,
        IListingReadOnlyRepository readRepository,
        IProductReadOnlyRepository productRepository,
        ISellerReadOnlyRepository sellerRepository,
        IUnitOfWork unitOfWork)
    {
        _writeRepository = writeRepository;
        _readRepository = readRepository;
        _productRepository = productRepository;
        _sellerRepository = sellerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseListingJson> Execute(Guid productId, RequestListingJson request)
    {
        if (await _productRepository.ExistsById(productId) == false)
            throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        await request.ValidateAndThrowOnFailures(productId, _sellerRepository, _readRepository, ignoredId: null);

        var listing = new Listing { ProductId = productId };
        listing.CopyFrom(request);

        await _writeRepository.Add(listing);
        await _unitOfWork.Commit();

        // Relê para a resposta trazer a loja e a situação.
        var pricing = new ProductPricing(await _readRepository.GetCurrent(productId), DateTime.UtcNow);

        return pricing.Listings.First(created => created.Current.Listing.Id == listing.Id).ToResponse();
    }
}
