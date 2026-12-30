using FluentMigrator.Runner;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Catalog;
using GuiaSimRacing.Domain.Repositories.Comparison;
using GuiaSimRacing.Domain.Repositories.Compatibility;
using GuiaSimRacing.Domain.Repositories.Component;
using GuiaSimRacing.Domain.Repositories.Listing;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Domain.Repositories.Seller;
using GuiaSimRacing.Domain.Repositories.Setup;
using GuiaSimRacing.Domain.Repositories.User;
using GuiaSimRacing.Domain.Security;
using GuiaSimRacing.Infrastructure.DataAccess.Repositories;
using GuiaSimRacing.Infrastructure.DataAccess;
using GuiaSimRacing.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace GuiaSimRacing.Infrastructure;

public static class DependencyInjectionExtension
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRepositories();

        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

        services.AddDbContext<GuiaSimRacingDbContext>(config =>
        {
            var connectionString = configuration.GetConnectionString("PG_CONN");

            config.UseNpgsql(connectionString);
        });

        services.AddFluentMigratorCore().ConfigureRunner(config =>
        {
            config
                .AddPostgres()
                .WithGlobalConnectionString(_ =>
                {
                    var connectionString = configuration.GetConnectionString("PG_CONN");

                    return connectionString!;
                })
                .ScanIn(Assembly.Load("GuiaSimRacing.Infrastructure"))
                .For.All();
        });
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IComponentWriteOnlyRepository, ComponentRepository>();
        services.AddScoped<IComponentUpdateOnlyRepository, ComponentRepository>();
        services.AddScoped<IComponentReadOnlyRepository, ComponentRepository>();

        services.AddScoped<IProductWriteOnlyRepository, ProductRepository>();
        services.AddScoped<IProductReadOnlyRepository, ProductRepository>();
        services.AddScoped<IProductUpdateOnlyRepository, ProductRepository>();

        services.AddScoped<ICompatibilityWriteOnlyRepository, CompatibilityRepository>();
        services.AddScoped<ICompatibilityReadOnlyRepository, CompatibilityRepository>();
        services.AddScoped<ICompatibilityUpdateOnlyRepository, CompatibilityRepository>();

        services.AddScoped<IComparisonWriteOnlyRepository, ComparisonRepository>();
        services.AddScoped<IComparisonReadOnlyRepository, ComparisonRepository>();
        services.AddScoped<IComparisonUpdateOnlyRepository, ComparisonRepository>();

        services.AddScoped<ISetupWriteOnlyRepository, SetupRepository>();
        services.AddScoped<ISetupReadOnlyRepository, SetupRepository>();
        services.AddScoped<ISetupUpdateOnlyRepository, SetupRepository>();

        services.AddScoped<ISellerWriteOnlyRepository, SellerRepository>();
        services.AddScoped<ISellerReadOnlyRepository, SellerRepository>();
        services.AddScoped<ISellerUpdateOnlyRepository, SellerRepository>();

        services.AddScoped<IListingWriteOnlyRepository, ListingRepository>();
        services.AddScoped<IListingReadOnlyRepository, ListingRepository>();
        services.AddScoped<IListingUpdateOnlyRepository, ListingRepository>();

        services.AddScoped<IUserReadOnlyRepository, UserRepository>();
        services.AddScoped<IUserUpdateOnlyRepository, UserRepository>();

        services.AddScoped<ICatalogImportWriteOnlyRepository, CatalogRepository>();
        services.AddScoped<ICatalogSummaryReadOnlyRepository, CatalogRepository>();
    }
}
