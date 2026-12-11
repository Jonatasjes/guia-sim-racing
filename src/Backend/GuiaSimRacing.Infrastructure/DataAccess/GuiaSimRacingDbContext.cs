using GuiaSimRacing.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GuiaSimRacing.Infrastructure.DataAccess;

internal class GuiaSimRacingDbContext : DbContext
{
    public GuiaSimRacingDbContext(DbContextOptions<GuiaSimRacingDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().Property(product => product.Tier).HasConversion<string>();

        modelBuilder.Entity<Product>()
            .HasMany(product => product.Categories)
            .WithMany()
            .UsingEntity(
                "ProductCategories",
                right => right.HasOne(typeof(Category)).WithMany().HasForeignKey("CategoryId"),
                left => left.HasOne(typeof(Product)).WithMany().HasForeignKey("ProductId"),
                join => join.HasKey("ProductId", "CategoryId"));
    }
}
