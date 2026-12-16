using GuiaSimRacing.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GuiaSimRacing.Infrastructure.DataAccess.Configurations;

internal class CompatibilityConfiguration : IEntityTypeConfiguration<Compatibility>
{
    public void Configure(EntityTypeBuilder<Compatibility> builder)
    {
        builder.ToTable("Compatibility");

        builder.Property(compatibility => compatibility.CompatibilityType).HasConversion<string>().HasMaxLength(20);
        builder.Property(compatibility => compatibility.ConnectionMode).HasConversion<string>().HasMaxLength(10);
        builder.Property(compatibility => compatibility.Notes).HasMaxLength(1000);
        builder.Property(compatibility => compatibility.SourceReference).HasMaxLength(500);

        builder.HasIndex(compatibility => new { compatibility.SourceId, compatibility.TargetId, compatibility.CompatibilityType }).IsUnique();

        builder.HasOne(compatibility => compatibility.Source)
            .WithMany()
            .HasForeignKey(compatibility => compatibility.SourceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(compatibility => compatibility.Target)
            .WithMany()
            .HasForeignKey(compatibility => compatibility.TargetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(compatibility => compatibility.Required)
            .WithMany()
            .HasForeignKey(compatibility => compatibility.RequiredId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
