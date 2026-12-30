using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Links;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Domain.Repositories.Setup;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Setups.Create;

/// <summary>Cria o setup. Sem slug no pedido, ele é gerado a partir do título.</summary>
public class CreateSetupUseCase : ICreateSetupUseCase
{
    private readonly ISetupWriteOnlyRepository _writeRepository;
    private readonly ISetupReadOnlyRepository _readRepository;
    private readonly IProductReadOnlyRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly SetupResponseBuilder _responseBuilder;

    public CreateSetupUseCase(
        ISetupWriteOnlyRepository writeRepository,
        ISetupReadOnlyRepository readRepository,
        IProductReadOnlyRepository productRepository,
        IUnitOfWork unitOfWork,
        SetupResponseBuilder responseBuilder)
    {
        _writeRepository = writeRepository;
        _readRepository = readRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _responseBuilder = responseBuilder;
    }

    public async Task<ResponseSetupJson> Execute(RequestSetupJson request)
    {
        await request.ValidateAndThrowOnFailures(_productRepository);

        var slug = string.IsNullOrWhiteSpace(request.Slug) ? Slug.From(request.Title) : request.Slug.Trim();

        // Título só com símbolos não gera slug.
        if (slug.Length == 0)
            throw new ErrorOnValidationException([ResourceMessagesException.SETUP_SLUG_INVALID]);

        if (await _readRepository.ExistsBySlug(slug, ignoredId: null))
            throw new ErrorOnValidationException([string.Format(ResourceMessagesException.SETUP_SLUG_ALREADY_EXISTS, slug)]);

        var setup = new Setup { Slug = slug };
        setup.CopyFrom(request);

        await _writeRepository.Add(setup);
        await _unitOfWork.Commit();

        // Relê para a resposta trazer os dados dos produtos.
        var saved = await _readRepository.GetById(setup.Id)
            ?? throw new NotFoundException(ResourceMessagesException.SETUP_NOT_FOUND);

        return await _responseBuilder.Build(saved, withIssues: true);
    }
}
