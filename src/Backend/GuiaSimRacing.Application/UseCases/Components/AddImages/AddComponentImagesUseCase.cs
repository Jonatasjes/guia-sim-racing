using GuiaSimRacing.Application.UseCases.Images;
using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Component;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Components.AddImages;

public class AddComponentImagesUseCase : IAddComponentImagesUseCase
{
    private readonly IComponentUpdateOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public AddComponentImagesUseCase(IComponentUpdateOnlyRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseImagesJson> Execute(Guid componentId, RequestAddImagesJson request)
    {
        var component = await _repository.GetById(componentId)
            ?? throw new NotFoundException(ResourceMessagesException.COMPONENT_NOT_FOUND);

        var imageUrls = component.ImageUrls.AppendImages(request);

        if (imageUrls is not null)
        {
            component.ImageUrls = imageUrls;
            await _unitOfWork.Commit();
        }

        return component.ImageUrls.ToImagesResponse();
    }
}
