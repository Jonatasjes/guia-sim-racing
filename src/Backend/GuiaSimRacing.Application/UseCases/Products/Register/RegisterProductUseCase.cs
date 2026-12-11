using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Category;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;
using Mapster;

namespace GuiaSimRacing.Application.UseCases.Products.Register;

public class RegisterProductUseCase : IRegisterProductUseCase
{
    private readonly IProductWriteOnlyRepository _repository;
    private readonly ICategoryUpdateOnlyRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterProductUseCase(
        IProductWriteOnlyRepository repository,
        ICategoryUpdateOnlyRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseRegisteredProductJson> Execute(RequestProductJson request)
    {
        ValidateAndThrowOnFailures(request);

        var categoryIds = request.CategoryIds.Distinct().ToList();

        var categories = await _categoryRepository.GetByIds(categoryIds);

        if (categories.Count != categoryIds.Count)
            throw new ErrorOnValidationException([ResourceMessagesException.CATEGORIES_NOT_FOUND]);

        var product = request.Adapt<Domain.Entities.Product>();
        product.Categories = categories;

        await _repository.Add(product);

        await _unitOfWork.Commit();

        return new ResponseRegisteredProductJson
        {
            Id = product.Id
        };
    }

    private static void ValidateAndThrowOnFailures(RequestProductJson request)
    {
        var result = new ProductValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).ToList());
    }
}
