using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Products.UpdateActive;

/// <summary>Ativa ou desativa o produto no site. Nada é apagado.</summary>
public class UpdateProductActiveUseCase : IUpdateProductActiveUseCase
{
    private readonly IProductUpdateOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductActiveUseCase(IProductUpdateOnlyRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid productId, RequestUpdateProductActiveJson request)
    {
        var product = await _repository.GetById(productId)
            ?? throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        product.IsActive = request.IsActive;
        await _unitOfWork.Commit();
    }
}
