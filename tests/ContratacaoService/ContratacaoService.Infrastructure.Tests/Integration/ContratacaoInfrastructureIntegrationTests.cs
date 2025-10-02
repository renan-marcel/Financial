using ContratacaoService.Application.Abstractions;
using ContratacaoService.Domain;
using ContratacaoService.Infrastructure.Persistence;
using ContratacaoService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace ContratacaoService.Infrastructure.Tests.Integration;

public class ContratacaoInfrastructureIntegrationTests
{
    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        services.AddDbContext<ContratacaoDbContext>(o => o.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddScoped<IContratacaoRepository, ContratacaoRepository>();
        services.AddScoped<IPropostaContratavelRepository, PropostaContratavelRepository>();

        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task Repos_via_DI_Deve_Persistir_Contratacao_e_Disponibilidade()
    {
        await using var provider = BuildProvider();
        using var scope = provider.CreateScope();

        var contratacoes = scope.ServiceProvider.GetRequiredService<IContratacaoRepository>();
        var propostas = scope.ServiceProvider.GetRequiredService<IPropostaContratavelRepository>();

        var propostaId = Guid.NewGuid();
        await propostas.AddAsync(new PropostaContratavel(propostaId), CancellationToken.None);
        await propostas.SaveChangesAsync(CancellationToken.None);

        (await propostas.ExistsAsync(propostaId)).ShouldBeTrue();

        var disponiveis = await propostas.GetAvailableForContractAsync(CancellationToken.None);
        disponiveis.ShouldContain(x => x.PropostaId == propostaId);

        await contratacoes.AddAsync(new Contratacao(propostaId, DateTimeOffset.UtcNow), CancellationToken.None);
        await contratacoes.SaveChangesAsync(CancellationToken.None);

        var disponiveis2 = await propostas.GetAvailableForContractAsync(CancellationToken.None);
        disponiveis2.ShouldNotContain(x => x.PropostaId == propostaId);

        var (items, total) = await contratacoes.GetPagedAsync(1, 10, null, null, CancellationToken.None);
        total.ShouldBe(1);
        items.ShouldNotBeEmpty();
    }
}
