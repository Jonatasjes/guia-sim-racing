using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace GuiaSimRacing.Api.Filters;

public class AcceptLanguageHeaderOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        operation.Parameters ??= [];

        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "Accept-Language",
            In = ParameterLocation.Header,
            Description = "Idioma da resposta. Valores aceitos: pt-BR, en, es.",
            Required = false,
            Schema = new OpenApiSchema { Type = JsonSchemaType.String }
        });
    }
}
