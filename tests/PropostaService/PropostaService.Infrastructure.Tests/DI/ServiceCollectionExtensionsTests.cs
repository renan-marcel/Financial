using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using PropostaService.Application.Abstractions;
using PropostaService.Infrastructure.Extensions;
using PropostaService.Infrastructure.Persistence;
using SharedKernel.Abstractions.Clock;
using Shouldly;

namespace PropostaService.Infrastructure.Tests.DI;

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
                ["ConnectionStrings:PropostasDb"] = "Host=localhost;Database=test;Username=postgres;Password=postgres",
                ["RabbitMQ:HostName"] = "localhost",
                ["RabbitMQ:UserName"] = "guest",
                ["RabbitMQ:Password"] = "guest",
                ["RabbitMQ:Port"] = "5672",
            })
            .Build();

        services.AddInfrastructureServices(cfg);

        await using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<PropostaDbContext>().ShouldNotBeNull();
        provider.GetRequiredService<IPropostaRepository>().ShouldNotBeNull();
        provider.GetRequiredService<IEventPublisher>().ShouldNotBeNull();
        provider.GetRequiredService<IDateTimeProvider>().ShouldNotBeNull();
        provider.GetRequiredService<HealthCheckService>().ShouldNotBeNull();
    }
}
