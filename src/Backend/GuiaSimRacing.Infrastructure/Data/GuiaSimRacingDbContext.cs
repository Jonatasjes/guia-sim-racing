using Microsoft.EntityFrameworkCore;
using GuiaSimRacing.Domain.Entities;

namespace GuiaSimRacing.Infrastructure.Data;

public sealed class GuiaSimRacingDbContext(DbContextOptions<GuiaSimRacingDbContext> options)
    : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GuiaSimRacingDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
