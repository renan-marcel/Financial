using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PropostaService.Application.Abstractions;
using PropostaService.Infrastructure.Messaging;
using PropostaService.Infrastructure.Persistence;
using PropostaService.Infrastructure.Repositories;
using RabbitMQ.Client;
using SharedKernel.Abstractions.Clock;

namespace PropostaService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<PropostaDbContext>(opt =>
        {
            opt.UseNpgsql(configuration.GetConnectionString("PropostasDb") ??
                          "Host=postgres;Database=propostas;Username=postgres;Password=postgres");
        });

        // Repositories
        services.AddScoped<IPropostaRepository, PropostaRepository>();

        // Clock provider
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        // MassTransit
        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((context, cfg) =>
            {
                var rabbitConfig = configuration.GetSection("RabbitMQ");
                cfg.Host(rabbitConfig["HostName"] ?? "rabbitmq", "/", h =>
                {
                    h.Username(rabbitConfig["UserName"] ?? "guest");
                    h.Password(rabbitConfig["Password"] ?? "guest");
                });

                // Configurar endpoints automaticamente com convenções do MassTransit
                cfg.ConfigureEndpoints(context, new KebabCaseEndpointNameFormatter("proposta", false));
            });
        });

        // Event Publisher
        services.AddScoped<IEventPublisher, MassTransitEventPublisher>();

        // HealthChecks
        services.AddHealthChecks()
            .AddNpgSql(configuration.GetConnectionString("PropostasDb") ??
                       "Host=postgres;Database=propostas;Username=postgres;Password=postgres")
            .AddRabbitMQ(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();
                var rabbitConfig = config.GetSection("RabbitMQ");
                var factory = new ConnectionFactory
                {
                    HostName = rabbitConfig["HostName"] ?? "rabbitmq",
                    UserName = rabbitConfig["UserName"] ?? "guest",
                    Password = rabbitConfig["Password"] ?? "guest",
                    Port = int.Parse(rabbitConfig["Port"] ?? "5672")
                };
                return factory.CreateConnectionAsync();
            });

        return services;
    }
}