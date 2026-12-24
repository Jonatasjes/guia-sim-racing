using GuiaSimRacing.Communication.Requests;
using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Seller;

namespace GuiaSimRacing.Application.UseCases.Sellers.Create;

/// <summary>Cadastra uma loja.</summary>
public class CreateSellerUseCase : ICreateSellerUseCase
{
    private readonly ISellerWriteOnlyRepository _writeRepository;
    private readonly ISellerReadOnlyRepository _readRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSellerUseCase(
        ISellerWriteOnlyRepository writeRepository,
        ISellerReadOnlyRepository readRepository,
        IUnitOfWork unitOfWork)
    {
        _writeRepository = writeRepository;
        _readRepository = readRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseSellerJson> Execute(RequestSellerJson request)
    {
        await request.ValidateAndThrowOnFailures(_readRepository, ignoredId: null);

        var seller = new Seller();
        seller.CopyFrom(request);

        await _writeRepository.Add(seller);
        await _unitOfWork.Commit();

        return seller.ToResponse([]);
    }
}
