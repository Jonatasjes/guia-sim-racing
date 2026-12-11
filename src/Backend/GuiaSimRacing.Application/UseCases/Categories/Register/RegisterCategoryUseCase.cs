using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Category;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;
using Mapster;

namespace GuiaSimRacing.Application.UseCases.Categories.Register;

public class RegisterCategoryUseCase : IRegisterCategoryUseCase
{
    private readonly ICategoryWriteOnlyRepository _writeOnlyRepository;
    private readonly ICategoryReadOnlyRepository _readOnlyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterCategoryUseCase(
        ICategoryWriteOnlyRepository writeOnlyRepository,
        ICategoryReadOnlyRepository readOnlyRepository,
        IUnitOfWork unitOfWork)
    {
        _writeOnlyRepository = writeOnlyRepository;
        _readOnlyRepository = readOnlyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseRegisteredCategoryJson> Execute(RequestCategoryJson request)
    {
        await Validate(request);

        var category = request.Adapt<Domain.Entities.Category>();

        await _writeOnlyRepository.Add(category);

        await _unitOfWork.Commit();

        return new ResponseRegisteredCategoryJson
        {
            Id = category.Id
        };
    }

    private async Task Validate(RequestCategoryJson request)
    {
        var result = new CategoryValidator().Validate(request);

        if (result.IsValid && await _readOnlyRepository.ExistsWithName(request.Name))
            result.Errors.Add(new FluentValidation.Results.ValidationFailure(nameof(request.Name), ResourceMessagesException.CATEGORY_ALREADY_EXISTS));

        if (result.Errors.Count > 0)
            throw new ErrorOnValidationException(result.Errors.Select(error => error.ErrorMessage).ToList());
    }
}
