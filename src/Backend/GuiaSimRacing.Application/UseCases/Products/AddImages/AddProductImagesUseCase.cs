using GuiaSimRacing.Application.UseCases.Images;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Products.AddImages;

public class AddProductImagesUseCase : IAddProductImagesUseCase
{
    private readonly IProductUpdateOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public AddProductImagesUseCase(IProductUpdateOnlyRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseImagesJson> Execute(Guid productId, RequestAddImagesJson request)
    {
        var product = await _repository.GetById(productId)
            ?? throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        var imageUrls = product.ImageUrls.AppendImages(request);

        if (imageUrls is not null)
        {
            product.ImageUrls = imageUrls;
            await _unitOfWork.Commit();
        }

        return product.ImageUrls.ToImagesResponse();
    }
}
