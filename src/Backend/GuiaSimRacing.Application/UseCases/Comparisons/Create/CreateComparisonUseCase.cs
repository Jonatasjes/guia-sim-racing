using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Links;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Comparison;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Comparisons.Create;

/// <summary>Cria a comparação. Sem slug no pedido, ele é gerado a partir do título.</summary>
public class CreateComparisonUseCase : ICreateComparisonUseCase
{
    private readonly IComparisonWriteOnlyRepository _writeRepository;
    private readonly IComparisonReadOnlyRepository _readRepository;
    private readonly IProductReadOnlyRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateComparisonUseCase(
        IComparisonWriteOnlyRepository writeRepository,
        IComparisonReadOnlyRepository readRepository,
        IProductReadOnlyRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _writeRepository = writeRepository;
        _readRepository = readRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseComparisonJson> Execute(RequestComparisonJson request)
    {
        await request.ValidateAndThrowOnFailures(_productRepository);

        var slug = string.IsNullOrWhiteSpace(request.Slug) ? Slug.From(request.Title) : request.Slug.Trim();

        // Título só com símbolos não gera slug.
        if (slug.Length == 0)
            throw new ErrorOnValidationException([ResourceMessagesException.COMPARISON_SLUG_INVALID]);

        if (await _readRepository.ExistsBySlug(slug, ignoredId: null))
            throw new ErrorOnValidationException([string.Format(ResourceMessagesException.COMPARISON_SLUG_ALREADY_EXISTS, slug)]);

        var comparison = new Comparison { Slug = slug };
        comparison.CopyFrom(request);

        await _writeRepository.Add(comparison);
        await _unitOfWork.Commit();

        // Relê para a resposta trazer os dados dos produtos.
        var created = await _readRepository.GetById(comparison.Id)
            ?? throw new NotFoundException(ResourceMessagesException.COMPARISON_NOT_FOUND);

        return created.ToResponse();
    }
}
