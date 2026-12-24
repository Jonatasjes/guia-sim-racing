using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Comparison;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Comparisons.Update;

/// <summary>Substitui os dados da comparação. Sem slug no pedido, o atual é mantido, para não quebrar links.</summary>
public class UpdateComparisonUseCase : IUpdateComparisonUseCase
{
    private readonly IComparisonUpdateOnlyRepository _updateRepository;
    private readonly IComparisonReadOnlyRepository _readRepository;
    private readonly IProductReadOnlyRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateComparisonUseCase(
        IComparisonUpdateOnlyRepository updateRepository,
        IComparisonReadOnlyRepository readRepository,
        IProductReadOnlyRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _updateRepository = updateRepository;
        _readRepository = readRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid id, RequestComparisonJson request)
    {
        var comparison = await _updateRepository.GetById(id)
            ?? throw new NotFoundException(ResourceMessagesException.COMPARISON_NOT_FOUND);

        await request.ValidateAndThrowOnFailures(_productRepository);

        if (string.IsNullOrWhiteSpace(request.Slug) == false)
        {
            var slug = request.Slug.Trim();

            if (await _readRepository.ExistsBySlug(slug, ignoredId: id))
                throw new ErrorOnValidationException([string.Format(ResourceMessagesException.COMPARISON_SLUG_ALREADY_EXISTS, slug)]);

            comparison.Slug = slug;
        }

        comparison.CopyFrom(request);

        await _unitOfWork.Commit();
    }
}
