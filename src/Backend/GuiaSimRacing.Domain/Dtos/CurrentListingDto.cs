using GuiaSimRacing.Domain.Entities;

namespace GuiaSimRacing.Domain.Dtos;

/// <param name="LatestPrice">Preço coletado mais recentemente. Null se o anúncio ainda não tem preço.</param>
public record CurrentListingDto(Listing Listing, Seller Seller, PriceSnapshot? LatestPrice);
