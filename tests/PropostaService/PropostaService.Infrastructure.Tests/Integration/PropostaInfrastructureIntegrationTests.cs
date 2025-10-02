using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PropostaService.Application.Abstractions;
using PropostaService.Domain;
using PropostaService.Infrastructure.Persistence;
using PropostaService.Infrastructure.Repositories;
using SharedKernel.ValueObjects;
using Shouldly;

namespace PropostaService.Infrastructure.Tests.Integration;

public class PropostaInfrastructureIntegrationTests
{
    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        // Minimal wiring for repository + DbContext using InMemory provider
        services.AddDbContext<PropostaDbContext>(o => o.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddScoped<IPropostaRepository, PropostaRepository>();

        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task Repo_via_DI_Deve_Persistir_e_Paginar()
    {
        await using var provider = BuildProvider();
        using var scope = provider.CreateScope();

        var repo = scope.ServiceProvider.GetRequiredService<IPropostaRepository>();

        // Add
        var p = new Proposta(Guid.NewGuid(), "Cliente Integração", "123", ValorMonetario.Criar(200), DateTimeOffset.UtcNow);
        await repo.AddAsync(p, CancellationToken.None);
        await repo.SaveChangesAsync(CancellationToken.None);

        // GetById
        var got = await repo.GetByIdAsync(p.Id, CancellationToken.None);
        got.ShouldNotBeNull();
        got!.Id.ShouldBe(p.Id);

        // Seed more and page
        for (int i = 0; i < 12; i++)
        {
            await repo.AddAsync(new Proposta(Guid.NewGuid(), $"C{i:00}", "123", ValorMonetario.Criar(100 + i), DateTimeOffset.UtcNow));
        }
        await repo.SaveChangesAsync();

        var (items, total) = await repo.ListAsync(2, 5, null, null, CancellationToken.None);
        total.ShouldBeGreaterThan(5);
        items.Count.ShouldBe(5);
    }
}
