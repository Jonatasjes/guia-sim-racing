using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.OpenApi;

namespace GuiaSimRacing.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddOpenApi(options =>
        {
            options.AddOperationTransformer((operation, _, _) =>
            {
                operation.Parameters ??= [];

                if (!operation.Parameters.OfType<OpenApiParameter>().Any(parameter =>
                        string.Equals(parameter.Name, "Accept-Language", StringComparison.OrdinalIgnoreCase)
                        && parameter.In == ParameterLocation.Header))
                {
                    operation.Parameters.Add(new OpenApiParameter
                    {
                        Name = "Accept-Language",
                        In = ParameterLocation.Header,
                        Description = "Idioma da resposta. Valores aceitos: pt-BR, en, es.",
                        Required = false,
                        Schema = new OpenApiSchema { Type = JsonSchemaType.String }
                    });
                }

                return Task.CompletedTask;
            });
        });

        services.Configure<RequestLocalizationOptions>(options =>
        {
            var supportedCultures = new[]
            {
                new CultureInfo("pt-BR"),
                new CultureInfo("en"),
                new CultureInfo("es")
            };

            options.DefaultRequestCulture = new RequestCulture("pt-BR");
            options.SupportedCultures = supportedCultures;
            options.SupportedUICultures = supportedCultures;
            options.RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider()];
        });

        return services;
    }
}
