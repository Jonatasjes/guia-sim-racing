using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Domain.Enums;
using GuiaSimRacing.Domain.Repositories.Setup;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess.Repositories;

internal sealed class SetupRepository : ISetupWriteOnlyRepository, ISetupReadOnlyRepository, ISetupUpdateOnlyRepository
{
    private readonly GuiaSimRacingDbContext _dbContext;

    public SetupRepository(GuiaSimRacingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Setup setup) => await _dbContext.Setups.AddAsync(setup);

    public async Task<bool> DeleteById(Guid id)
    {
        var rows = await _dbContext.Setups
            .Where(setup => setup.Id == id)
            .ExecuteDeleteAsync();

        return rows > 0;
    }

    public async Task<List<Setup>> GetAll(bool onlyVisible)
    {
        var setups = await WithProducts(onlyVisible ? Visible() : _dbContext.Setups)
            .OrderByDescending(setup => setup.UpdatedAt)
            .ThenBy(setup => setup.Id)
            .ToListAsync();

        if (onlyVisible)
            setups.ForEach(setup => setup.RemoveInactiveProducts());

        return setups;
    }

    public async Task<Setup?> GetById(Guid id) =>
        await WithProducts(_dbContext.Setups).SingleOrDefaultAsync(setup => setup.Id == id);

    public async Task<Setup?> GetVisibleBySlug(string slug)
    {
        var setup = await WithProducts(Visible()).SingleOrDefaultAsync(setup => setup.Slug == slug);

        setup?.RemoveInactiveProducts();

        return setup;
    }

    public async Task<bool> ExistsBySlug(string slug, Guid? ignoredId)
    {
        return await _dbContext.Setups.AnyAsync(setup => setup.Slug == slug && setup.Id != ignoredId);
    }

    async Task<Setup?> ISetupUpdateOnlyRepository.GetById(Guid id)
    {
        return await _dbContext.Setups
            .Include(setup => setup.Products)
            .FirstOrDefaultAsync(setup => setup.Id == id);
    }

    /// <summary>
    /// O que o site pode mostrar: publicados e com todos os produtos (mesma regra de
    /// <see cref="Setup.IsComplete"/>, aqui em SQL).
    /// </summary>
    private IQueryable<Setup> Visible()
    {
        return _dbContext.Setups.Where(setup =>
            setup.Status == SetupStatus.Published &&
            setup.ProductCount > 0 &&
            setup.Products.Count(setupProduct => setupProduct.IsOptional == false && setupProduct.Product.IsActive) == setup.ProductCount);
    }

    // Os componentes vêm junto para a imagem do produto e para conferir as compatibilidades.
    private static IQueryable<Setup> WithProducts(IQueryable<Setup> query)
    {
        return query
            .AsNoTracking()
            .AsSplitQuery()
            .Include(setup => setup.Products)
                .ThenInclude(setupProduct => setupProduct.Product)
                    .ThenInclude(product => product.Components)
                        .ThenInclude(productComponent => productComponent.Component);
    }
}
