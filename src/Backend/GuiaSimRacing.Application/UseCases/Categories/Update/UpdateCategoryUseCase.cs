using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Category;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Categories.Update;

public class UpdateCategoryUseCase : IUpdateCategoryUseCase
{
    private readonly ICategoryUpdateOnlyRepository _updateOnlyRepository;
    private readonly ICategoryReadOnlyRepository _readOnlyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCategoryUseCase(
        ICategoryUpdateOnlyRepository updateOnlyRepository,
        ICategoryReadOnlyRepository readOnlyRepository,
        IUnitOfWork unitOfWork)
    {
        _updateOnlyRepository = updateOnlyRepository;
        _readOnlyRepository = readOnlyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid id, RequestCategoryJson request)
    {
        var category = await _updateOnlyRepository.GetById(id);

        if (category is null)
            throw new NotFoundException(ResourceMessagesException.CATEGORY_NOT_FOUND);

        await Validate(id, request);

        category.Name = request.Name;

        await _unitOfWork.Commit();
    }

    private async Task Validate(Guid id, RequestCategoryJson request)
    {
        var result = new CategoryValidator().Validate(request);

        if (result.IsValid && await _readOnlyRepository.ExistsWithName(request.Name, ignoreId: id))
            result.Errors.Add(new FluentValidation.Results.ValidationFailure(nameof(request.Name), ResourceMessagesException.CATEGORY_ALREADY_EXISTS));

        if (result.Errors.Count > 0)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).ToList());
    }
}
