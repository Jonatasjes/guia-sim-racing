using GuiaSimRacing.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GuiaSimRacing.Infrastructure.DataAccess.Configurations;

internal class SetupConfiguration : IEntityTypeConfiguration<Setup>
{
    public void Configure(EntityTypeBuilder<Setup> builder)
    {
        builder.ToTable("Setups");

        builder.Property(setup => setup.Slug).HasMaxLength(150);
        builder.HasIndex(setup => setup.Slug).IsUnique();
        builder.Property(setup => setup.Title).HasMaxLength(200);
        builder.Property(setup => setup.Summary).HasMaxLength(500);
        builder.Property(setup => setup.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasMany(setup => setup.Products)
            .WithOne(setupProduct => setupProduct.Setup)
            .HasForeignKey(setupProduct => setupProduct.SetupId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal class SetupProductConfiguration : IEntityTypeConfiguration<SetupProduct>
{
    public void Configure(EntityTypeBuilder<SetupProduct> builder)
    {
        builder.ToTable("SetupProducts");

        builder.HasKey(setupProduct => new { setupProduct.SetupId, setupProduct.ProductId });
        builder.Property(setupProduct => setupProduct.Note).HasMaxLength(200);

        // Excluir um produto tira ele do setup, sem excluir o setup, que fica incompleto.
        builder.HasOne(setupProduct => setupProduct.Product)
            .WithMany()
            .HasForeignKey(setupProduct => setupProduct.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
