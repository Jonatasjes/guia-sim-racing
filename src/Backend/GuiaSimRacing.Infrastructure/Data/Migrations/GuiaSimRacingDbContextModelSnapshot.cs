using GuiaSimRacing.Domain.Entities;
using GuiaSimRacing.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GuiaSimRacing.Infrastructure.Data.Migrations;

[DbContext(typeof(GuiaSimRacingDbContext))]
partial class GuiaSimRacingDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.15")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        NpgsqlModelBuilderExtensions.UseIdentityAlwaysColumns(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products", table =>
                table.HasCheckConstraint(
                    "CK_Products_Tier",
                    "tier IN ('entry', 'intermediate', 'professional')"));

            entity.Property(product => product.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnType("bigint")
                .HasColumnName("id");

            entity.Property(product => product.Name)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("character varying(200)")
                .HasColumnName("name");

            entity.Property(product => product.Brand)
                .HasMaxLength(100)
                .HasColumnType("character varying(100)")
                .HasColumnName("brand");

            entity.Property(product => product.Model)
                .HasMaxLength(150)
                .HasColumnType("character varying(150)")
                .HasColumnName("model");

            entity.Property(product => product.Category)
                .HasMaxLength(100)
                .HasColumnType("character varying(100)")
                .HasColumnName("category");

            entity.Property(product => product.Tier)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnType("character varying(20)")
                .HasColumnName("tier");

            entity.Property(product => product.ReviewContent)
                .HasColumnType("text")
                .HasColumnName("review_content");

            entity.Property(product => product.YoutubeUrl)
                .HasColumnType("text")
                .HasColumnName("youtube_url");

            entity.HasKey(product => product.Id)
                .HasName("PK_Products");
        });
#pragma warning restore 612, 618
    }
}
