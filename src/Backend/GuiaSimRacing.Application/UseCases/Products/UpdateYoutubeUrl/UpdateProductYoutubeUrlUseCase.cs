using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Products.UpdateYoutubeUrl;

/// <summary>Grava (ou remove, se vier vazio) o link do vídeo de review do produto.</summary>
public class UpdateProductYoutubeUrlUseCase : IUpdateProductYoutubeUrlUseCase
{
    private readonly IProductUpdateOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductYoutubeUrlUseCase(IProductUpdateOnlyRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid productId, RequestUpdateYoutubeUrlJson request)
    {
        var result = new RequestUpdateYoutubeUrlValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());

        var product = await _repository.GetById(productId)
            ?? throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        var youtubeUrl = string.IsNullOrWhiteSpace(request.YoutubeUrl) ? null : request.YoutubeUrl.Trim();

        if (product.YoutubeUrl == youtubeUrl)
            return;

        product.SetYoutubeUrl(youtubeUrl, DateTime.UtcNow);
        await _unitOfWork.Commit();
    }
}
