using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Products.UpdateNotes;

/// <summary>Grava (ou remove, se vier vazia) a visão geral do produto.</summary>
public class UpdateProductNotesUseCase : IUpdateProductNotesUseCase
{
    private readonly IProductUpdateOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductNotesUseCase(IProductUpdateOnlyRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid productId, RequestUpdateProductNotesJson request)
    {
        var result = new RequestUpdateProductNotesValidator().Validate(request);

        if (result.IsValid == false)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).Distinct().ToList());

        var product = await _repository.GetById(productId)
            ?? throw new NotFoundException(ResourceMessagesException.PRODUCT_NOT_FOUND);

        // Quebras de linha do Windows viram "\n", como no resto do catálogo.
        var notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Replace("\r\n", "\n").Trim();

        if (product.Notes == notes)
            return;

        product.Notes = notes;
        await _unitOfWork.Commit();
    }
}
