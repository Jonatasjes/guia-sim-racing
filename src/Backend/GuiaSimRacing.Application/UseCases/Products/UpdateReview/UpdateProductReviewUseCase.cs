using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Products.UpdateReview;

/// <summary>Grava (ou remove, se vier vazio) o texto do review do produto.</summary>
public class UpdateProductReviewUseCase : IUpdateProductReviewUseCase
{
    private readonly IProductUpdateOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductReviewUseCase(IProductUpdateOnlyRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid productId, RequestUpdateReviewJson request)
    {
        var result = new RequestUpdateReviewValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());

        var product = await _repository.GetById(productId)
            ?? throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        var content = string.IsNullOrWhiteSpace(request.ReviewContent) ? null : request.ReviewContent.Trim();

        if (product.ReviewContent == content)
            return;

        product.SetReviewContent(content, DateTime.UtcNow);
        await _unitOfWork.Commit();
    }
}
