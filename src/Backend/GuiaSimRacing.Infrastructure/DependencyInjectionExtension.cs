using FluentMigrator.Runner;
using GuiaSimRacing.Domain.Repositories;
using GuiaSimRacing.Domain.Repositories.Category;
using GuiaSimRacing.Domain.Repositories.Product;
using GuiaSimRacing.Infrastructure.DataAccess;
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

        services.AddScoped<IProductReadOnlyRepository, DataAccess.Repositories.ProductRepository>();
        services.AddScoped<IProductWriteOnlyRepository, DataAccess.Repositories.ProductRepository>();
        services.AddScoped<IProductUpdateOnlyRepository, DataAccess.Repositories.ProductRepository>();

        services.AddScoped<ICategoryReadOnlyRepository, DataAccess.Repositories.CategoryRepository>();
        services.AddScoped<ICategoryWriteOnlyRepository, DataAccess.Repositories.CategoryRepository>();
        services.AddScoped<ICategoryUpdateOnlyRepository, DataAccess.Repositories.CategoryRepository>();
    }
}
