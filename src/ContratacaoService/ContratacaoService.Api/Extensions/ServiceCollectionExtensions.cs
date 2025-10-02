using ContratacaoService.Api.Configuration;
using ContratacaoService.Api.Converters;
using ContratacaoService.Api.Endpoints;
using ContratacaoService.Api.Middlewares;
using Microsoft.AspNetCore.Http.Json;
using Scalar.AspNetCore;
using Serilog;

namespace ContratacaoService.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        // Configurar JSON com conversores personalizados
        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.Converters.Add(new ValorMonetarioJsonConverter());
            options.SerializerOptions.Converters.Add(new ValorMonetarioNullableJsonConverter());
        });
         
        // CORS (liberado)
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", b =>
                b.AllowAnyOrigin()
                 .AllowAnyMethod()
                 .AllowAnyHeader());
        });

        // Minimal APIs não requerem AddControllers

        // API Documentation (Swashbuckle)
        services.AddSwaggerConfiguration();

        return services;
    }

    public static IServiceCollection AddLogging(this IServiceCollection services)
    {
        // Serilog já configurado no Program.cs, apenas retornamos os services
        return services;
    }

    public static WebApplication UseApiServices(this WebApplication app)
    {
        // Problem Details Middleware
        app.UseMiddleware<ProblemDetailsMiddleware>();

        // Database Configuration and Migrations
        if (app.Environment.IsDevelopment())
        {
            Log.Information("Configurando banco de dados para ambiente de desenvolvimento");
            app.ConfigureDevelopmentDatabase<ContratacaoService.Infrastructure.Persistence.ContratacaoDbContext>();
        }

        // CORS
        app.UseCors("AllowAll");

        // API Documentation (Swashbuckle)
        app.UseSwaggerConfiguration(app.Environment);

        // OpenAPI in Development (Scalar)
        if (app.Environment.IsDevelopment())
        {
            // Configure Scalar para consumir o documento do Swashbuckle em /api-docs/{documentName}/swagger.json
            app.MapScalarApiReference(options =>
            {
                options
                    .WithTitle("Contratacao Service API")
                    .WithTheme(ScalarTheme.Purple)
                    .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
                    .WithModels(true)
                    .WithDocumentDownloadType(DocumentDownloadType.Both)
                    .WithSearchHotKey("k")
                    .WithOpenApiRoutePattern("/api-docs/{documentName}/swagger.json");
            });
        }

        // Request Logging
        app.UseSerilogRequestLogging();

        // Minimal API endpoints
        app.MapContratacoesEndpoints();

        // HealthChecks
        app.MapHealthChecks("/healthz", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions());

        return app;
    }
}