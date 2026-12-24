using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Repositories.Seller;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class SellerRepository : ISellerWriteOnlyRepository, ISellerReadOnlyRepository, ISellerUpdateOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public SellerRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Seller seller) => await _dbContext.Sellers.AddAsync(seller);

    public async Task<List<Seller>> GetAll()
    {
        return await _dbContext.Sellers
            .AsNoTracking()
            .OrderBy(seller => seller.Name)
            .ToListAsync();
    }

    public async Task<bool> ExistsById(Guid id) => await _dbContext.Sellers.AnyAsync(seller => seller.Id == id);

    public async Task<bool> ExistsByName(string name, Guid? ignoredId)
    {
        // Os dois lados em minúsculas pelo banco, igual ao índice único.
        return await _dbContext.Sellers.AnyAsync(seller => seller.Name.ToLower() == name.ToLower() && seller.Id != ignoredId);
    }

    public async Task<Seller?> GetById(Guid id)
    {
        return await _dbContext.Sellers.FirstOrDefaultAsync(seller => seller.Id == id);
    }
}
