using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Domain.Repositories.Setup;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Setups.Update;

/// <summary>Substitui os dados do setup. Sem slug no pedido, o atual é mantido, para não quebrar links.</summary>
public class UpdateSetupUseCase : IUpdateSetupUseCase
{
    private readonly ISetupUpdateOnlyRepository _updateRepository;
    private readonly ISetupReadOnlyRepository _readRepository;
    private readonly IProductReadOnlyRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly SetupResponseBuilder _responseBuilder;

    public UpdateSetupUseCase(
        ISetupUpdateOnlyRepository updateRepository,
        ISetupReadOnlyRepository readRepository,
        IProductReadOnlyRepository productRepository,
        IUnitOfWork unitOfWork,
        SetupResponseBuilder responseBuilder)
    {
        _updateRepository = updateRepository;
        _readRepository = readRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _responseBuilder = responseBuilder;
    }

    public async Task<ResponseSetupJson> Execute(Guid id, RequestSetupJson request)
    {
        var setup = await _updateRepository.GetById(id)
            ?? throw new NotFoundException(ResourceMessagesException.SETUP_NOT_FOUND);

        await request.ValidateAndThrowOnFailures(_productRepository);

        if (string.IsNullOrWhiteSpace(request.Slug) == false)
        {
            var slug = request.Slug.Trim();

            if (await _readRepository.ExistsBySlug(slug, ignoredId: id))
                throw new ErrorOnValidationException([string.Format(ResourceMessagesException.SETUP_SLUG_ALREADY_EXISTS, slug)]);

            setup.Slug = slug;
        }

        setup.CopyFrom(request);

        await _unitOfWork.Commit();

        // Relê para a resposta trazer os dados dos produtos.
        var saved = await _readRepository.GetById(setup.Id)
            ?? throw new NotFoundException(ResourceMessagesException.SETUP_NOT_FOUND);

        return await _responseBuilder.Build(saved, withIssues: true);
    }
}
