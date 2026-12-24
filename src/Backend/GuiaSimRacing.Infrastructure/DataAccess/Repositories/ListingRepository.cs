using GuiaSimRacing.Domain.Dtos;
using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Listing;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class ListingRepository : IListingWriteOnlyRepository, IListingReadOnlyRepository, IListingUpdateOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public ListingRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Listing listing) => await _dbContext.Listings.AddAsync(listing);

    public async Task AddPrice(PriceSnapshot price) => await _dbContext.PriceSnapshots.AddAsync(price);

    public async Task<bool> DeletePrice(Guid listingId, Guid priceId)
    {
        var rows = await _dbContext.PriceSnapshots
            .Where(price => price.Id == priceId && price.ListingId == listingId)
            .ExecuteDeleteAsync();

        return rows > 0;
    }

    public async Task<List<CurrentListingDto>> GetCurrent(Guid? productId = null)
    {
        var query = _dbContext.Listings.AsNoTracking();

        if (productId is not null)
            query = query.Where(listing => listing.ProductId == productId);

        // O Id (v7, em ordem de criação) desempata preços com a mesma data.
        return await query
            .Select(listing => new CurrentListingDto(
                listing,
                listing.Seller,
                listing.Prices
                    .OrderByDescending(price => price.CollectedAt)
                    .ThenByDescending(price => price.Id)
                    .FirstOrDefault()))
            .ToListAsync();
    }

    public async Task<List<PriceSnapshot>> GetPriceHistory(Guid productId, DateTime since)
    {
        return await _dbContext.PriceSnapshots
            .AsNoTracking()
            .Where(price => price.Listing.ProductId == productId && price.CollectedAt >= since)
            .OrderBy(price => price.CollectedAt)
            .ThenBy(price => price.Id)
            .ToListAsync();
    }

    public async Task<Dictionary<string, int>> GetSoldByCounts(Guid sellerId)
    {
        return await _dbContext.PriceSnapshots
            .Where(price => price.Listing.SellerId == sellerId && price.SoldBy != null)
            .GroupBy(price => price.SoldBy!)
            .Select(group => new { Name = group.Key, Count = group.Count() })
            .ToDictionaryAsync(group => group.Name, group => group.Count);
    }

    public async Task<bool> Exists(Guid productId, Guid sellerId, string url, Guid? ignoredId)
    {
        return await _dbContext.Listings.AnyAsync(listing =>
            listing.ProductId == productId &&
            listing.SellerId == sellerId &&
            listing.Url == url &&
            listing.Id != ignoredId);
    }

    public async Task<Listing?> GetById(Guid id)
    {
        return await _dbContext.Listings.FirstOrDefaultAsync(listing => listing.Id == id);
    }

    public async Task<PriceSnapshot?> GetLatestPrice(Guid listingId)
    {
        return await _dbContext.PriceSnapshots
            .Where(price => price.ListingId == listingId)
            .OrderByDescending(price => price.CollectedAt)
            .ThenByDescending(price => price.Id)
            .FirstOrDefaultAsync();
    }
}
