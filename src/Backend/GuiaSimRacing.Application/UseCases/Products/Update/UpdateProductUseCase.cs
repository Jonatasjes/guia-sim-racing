using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Category;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Products.Update;

public class UpdateProductUseCase : IUpdateProductUseCase
{
    private readonly IProductUpdateOnlyRepository _repository;
    private readonly ICategoryUpdateOnlyRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductUseCase(
        IProductUpdateOnlyRepository repository,
        ICategoryUpdateOnlyRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid id, RequestProductJson request)
    {
        request.ValidateAndThrowOnFailures();

        var product = await _repository.GetById(id);

        if (product is null)
            throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        var categories = await _categoryRepository.GetByIdsOrThrow(request.CategoryIds);

        product.ApplyChanges(request, categories);

        await _unitOfWork.Commit();
    }
}
