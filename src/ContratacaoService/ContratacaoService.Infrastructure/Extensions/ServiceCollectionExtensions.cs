using ContratacaoService.Application.Abstractions;
using ContratacaoService.Infrastructure.Messaging;
using ContratacaoService.Infrastructure.Persistence;
using ContratacaoService.Infrastructure.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using SharedKernel.Abstractions.Clock;

namespace ContratacaoService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("ContratacoesDb");

        // DbContext
        services.AddDbContext<ContratacaoDbContext>(
            options => options
                .UseNpgsql(connectionString, npgsqlOptions =>
                    npgsqlOptions.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Default))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IContratacaoDbContext>(sp => sp.GetRequiredService<ContratacaoDbContext>());

        // Repositories
        services.AddScoped<IContratacaoRepository, ContratacaoRepository>();
        services.AddScoped<IPropostaContratavelRepository, PropostaContratavelRepository>();

        // Clock provider
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        // MassTransit
        services.AddMassTransit(x =>
        {
            // Adicionar o consumer
            x.AddConsumer<PropostaAprovadaConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                var rabbitConfig = configuration.GetSection("RabbitMQ");
                cfg.Host(rabbitConfig["HostName"] ?? "rabbitmq", "/", h =>
                {
                    h.Username(rabbitConfig["UserName"] ?? "guest");
                    h.Password(rabbitConfig["Password"] ?? "guest");
                });

                // Configurar endpoint específico para o consumer
                cfg.ReceiveEndpoint("contratacao-proposta-aprovada", e =>
                {
                    e.ConfigureConsumer<PropostaAprovadaConsumer>(context);

                    // Configurações de retry específicas para este consumer
                    e.UseMessageRetry(r => r.Intervals(
                        TimeSpan.FromSeconds(1),
                        TimeSpan.FromSeconds(5),
                        TimeSpan.FromSeconds(15),
                        TimeSpan.FromSeconds(30)
                    ));

                    // Configurações adicionais da fila
                    e.PrefetchCount = 10; // Número de mensagens a serem pré-carregadas
                    e.UseConcurrencyLimit(5); // Limite de processamento concorrente
                });

                // Configurar endpoints automaticamente para outros consumers (se houver)
                cfg.ConfigureEndpoints(context, new KebabCaseEndpointNameFormatter("contratacao", false));
            });
        });

        // HealthChecks
        services.AddHealthChecks()
            .AddNpgSql(configuration.GetConnectionString("ContratacoesDb") ??
                       "Host=postgres;Database=contratacoes;Username=postgres;Password=postgres")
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