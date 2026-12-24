using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Seller;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;

namespace GuiaSimRacing.Application.UseCases.Sellers.GetSoldBy;

/// <summary>Quem já vendeu no marketplace, do mais usado para o menos usado, para sugerir ao lançar um preço.</summary>
public class GetSoldByNamesUseCase : IGetSoldByNamesUseCase
{
    private readonly ISellerReadOnlyRepository _sellerRepository;
    private readonly IListingReadOnlyRepository _listingRepository;

    public GetSoldByNamesUseCase(ISellerReadOnlyRepository sellerRepository, IListingReadOnlyRepository listingRepository)
    {
        _sellerRepository = sellerRepository;
        _listingRepository = listingRepository;
    }

    public async Task<List<string>> Execute(Guid sellerId)
    {
        if (await _sellerRepository.ExistsById(sellerId) == false)
            throw new NotFoundException(ResourceMessagesException.SELLER_NOT_FOUND);

        var names = await _listingRepository.GetSoldByCounts(sellerId);

        // "Loja XYZ" e "loja xyz" são o mesmo vendedor; fica a grafia mais usada.
        return names
            .GroupBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(group => group.Sum(pair => pair.Value))
            .ThenBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.MaxBy(pair => pair.Value).Key)
            .ToList();
    }
}
