using ContratacaoService.Api.Swagger;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace ContratacaoService.Api.Configuration;

public static class SwaggerConfiguration
{
    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Contratacao Service API",
                Version = "v1",
                Description = "API para gerenciamento de contratações de seguros",
                Contact = new OpenApiContact
                {
                    Name = "Insurance Platform Team",
                    Email = "team@insuranceplatform.com"
                },
                License = new OpenApiLicense
                {
                    Name = "MIT License",
                    Url = new Uri("https://opensource.org/licenses/MIT")
                }
            });

            // Include XML comments
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                c.IncludeXmlComments(xmlPath);
            }

            // For Minimal APIs, prefer tags from endpoint metadata
            c.DocInclusionPredicate((name, api) => true);

            // Custom operation filters
            c.OperationFilter<AddResponseHeadersFilter>();
            c.SchemaFilter<EnumSchemaFilter>();

            // Schema filter para ValorMonetario
            c.SchemaFilter<ValorMonetarioSchemaFilter>();

            // OAuth2 (Keycloak)
            var authority = Environment.GetEnvironmentVariable("KEYCLOAK_AUTHORITY");
            c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri($"{authority}/protocol/openid-connect/auth"),
                        TokenUrl = new Uri($"{authority}/protocol/openid-connect/token"),
                        Scopes = new Dictionary<string, string>
                        {
                            { "openid", "OpenID" },
                            { "profile", "User profile" }
                        }
                    }
                }
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "oauth2"
                        }
                    },
                    new [] { "openid", "profile" }
                }
            });
        });

        return services;
    }

    public static IApplicationBuilder UseSwaggerConfiguration(this IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment() || env.IsStaging())
        {
            app.UseSwagger(c =>
            {
                c.RouteTemplate = "api-docs/{documentName}/swagger.json";
            });

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/api-docs/v1/swagger.json", "Contratacao Service API v1");
                c.RoutePrefix = "swagger";
                c.DisplayRequestDuration();
                c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
                c.DefaultModelsExpandDepth(2);
                c.DefaultModelRendering(Swashbuckle.AspNetCore.SwaggerUI.ModelRendering.Model);
                c.EnableDeepLinking();
                c.EnableFilter();
                c.EnableValidator();

                // OAuth2 UI
                var clientId = Environment.GetEnvironmentVariable("KEYCLOAK_SWAGGER_CLIENT_ID") ?? "contratacao-api";
                c.OAuthClientId(clientId);
                c.OAuthUsePkce();
                c.OAuthScopeSeparator(" ");
            });
        }

        return app;
    }
}

// Custom filters for enhanced documentation
public class AddResponseHeadersFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.Responses.ContainsKey("200"))
        {
            operation.Responses["200"].Headers ??= new Dictionary<string, OpenApiHeader>();
            if (!operation.Responses["200"].Headers.Any(x => x.Key == "X-Request-Id"))
            {
                operation.Responses["200"].Headers.Add("X-Request-Id", new OpenApiHeader
                {
                    Description = "Identificador único da requisição",
                    Schema = new OpenApiSchema { Type = "string" }
                });
            }
        }
    }
}

public class EnumSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type.IsEnum)
        {
            schema.Enum.Clear();
            foreach (var enumValue in Enum.GetValues(context.Type))
            {
                schema.Enum.Add(new Microsoft.OpenApi.Any.OpenApiString(enumValue.ToString()));
            }
        }
    }
}