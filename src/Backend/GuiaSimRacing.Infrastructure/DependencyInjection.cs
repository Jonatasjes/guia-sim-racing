using GuiaSimRacing.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GuiaSimRacing.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("GuiaSimRacing")
            ?? throw new InvalidOperationException(
                "A conexão 'GuiaSimRacing' não foi configurada. Defina ConnectionStrings__GuiaSimRacing.");

        services.AddDbContext<GuiaSimRacingDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }
}
