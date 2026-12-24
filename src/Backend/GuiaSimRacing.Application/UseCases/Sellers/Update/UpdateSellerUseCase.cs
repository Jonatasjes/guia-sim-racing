using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Seller;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Sellers.Update;

/// <summary>Substitui os dados da loja. Desativar tira os anúncios dela das contas, sem apagar nada.</summary>
public class UpdateSellerUseCase : IUpdateSellerUseCase
{
    private readonly ISellerUpdateOnlyRepository _updateRepository;
    private readonly ISellerReadOnlyRepository _readRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSellerUseCase(
        ISellerUpdateOnlyRepository updateRepository,
        ISellerReadOnlyRepository readRepository,
        IUnitOfWork unitOfWork)
    {
        _updateRepository = updateRepository;
        _readRepository = readRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid id, RequestSellerJson request)
    {
        var seller = await _updateRepository.GetById(id)
            ?? throw new NotFoundException(ResourceMessagesException.SELLER_NOT_FOUND);

        await request.ValidateAndThrowOnFailures(_readRepository, ignoredId: id);

        seller.CopyFrom(request);

        await _unitOfWork.Commit();
    }
}
