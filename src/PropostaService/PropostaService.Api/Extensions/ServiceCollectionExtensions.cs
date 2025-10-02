using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.IdentityModel.Tokens;
using PropostaService.Api.Auth;
using PropostaService.Api.Configuration;
using PropostaService.Api.Converters;
using PropostaService.Api.Endpoints;
using PropostaService.Api.Middlewares;
using Scalar.AspNetCore;
using Serilog;
using SharedKernel.Abstractions.Identity;

namespace PropostaService.Api.Extensions;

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

        // AuthN/AuthZ (Keycloak)
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, KeycloakCurrentUser>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                var authority = Environment.GetEnvironmentVariable("KEYCLOAK_AUTHORITY") ?? "http://keycloak:8080/realms/insurance";
                options.Authority = authority; // e.g., http://keycloak:8080/realms/insurance
                options.RequireHttpsMetadata = false; // aceitar conexões não seguras em dev
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.FromMinutes(2)
                };
            });
        services.AddAuthorization();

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
            app.ConfigureDevelopmentDatabase<PropostaService.Infrastructure.Persistence.PropostaDbContext>();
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
                    .WithTitle("Proposta Service API")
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

        // AuthN/AuthZ
        app.UseAuthentication();
        app.UseAuthorization();

        // Minimal API endpoints
        app.MapPropostasEndpoints();

        // HealthChecks
        app.MapHealthChecks("/healthz", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions());

        return app;
    }
}