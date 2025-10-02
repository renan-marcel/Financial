using ContratacaoService.Application.Abstractions;
using ContratacaoService.Infrastructure.Extensions;
using ContratacaoService.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using SharedKernel.Abstractions.Clock;
using Shouldly;

namespace ContratacaoService.Infrastructure.Tests.DI;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public async Task AddInfrastructureServices_Registra_DbContext_Repos_Messaging_HealthChecks()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        var cfg = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:ContratacoesDb"] = "Host=localhost;Database=test;Username=postgres;Password=postgres",
                ["RabbitMQ:HostName"] = "localhost",
                ["RabbitMQ:UserName"] = "guest",
                ["RabbitMQ:Password"] = "guest",
                ["RabbitMQ:Port"] = "5672",
            })
            .Build();

        services.AddInfrastructureServices(cfg);

        await using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<ContratacaoDbContext>().ShouldNotBeNull();
        provider.GetRequiredService<IContratacaoRepository>().ShouldNotBeNull();
        provider.GetRequiredService<IPropostaContratavelRepository>().ShouldNotBeNull();
        provider.GetRequiredService<IDateTimeProvider>().ShouldNotBeNull();
        provider.GetRequiredService<HealthCheckService>().ShouldNotBeNull();
    }
}
