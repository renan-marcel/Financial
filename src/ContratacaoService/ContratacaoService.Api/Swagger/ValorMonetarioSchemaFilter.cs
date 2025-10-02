using Microsoft.OpenApi.Models;
using SharedKernel.ValueObjects;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ContratacaoService.Api.Swagger;

/// <summary>
/// Schema filter para configurar como o tipo ValorMonetario aparece na documentação do Swagger
/// </summary>
public class ValorMonetarioSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type == typeof(ValorMonetario) || context.Type == typeof(ValorMonetario?))
        {
            schema.Type = "number";
            schema.Format = "decimal";
            schema.Example = new Microsoft.OpenApi.Any.OpenApiDouble(1000.50);
            schema.Description = "Valor monetário (deve ser um número positivo)";
            schema.Minimum = 0.01m;

            // Remove propriedades do record struct que não queremos expor
            schema.Properties?.Clear();
            schema.AdditionalPropertiesAllowed = false;
        }
    }
}