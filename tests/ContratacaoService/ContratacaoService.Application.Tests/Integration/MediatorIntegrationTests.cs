using ContratacaoService.Application.Abstractions;
using ContratacaoService.Application.Contratacoes;
using ContratacaoService.Application.Extensions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Abstractions.Clock;
using Shouldly;

namespace ContratacaoService.Application.Tests.Integration;

public class MediatorIntegrationTests
{
    private sealed class FixedClock : IDateTimeProvider
    {
        public DateTime UtcNow { get; }
        public FixedClock(DateTime utcNow) => UtcNow = utcNow;
    }

    private sealed class PropostaRepoFake : IPropostaContratavelRepository
    {
        public bool Exists { get; set; }
        public IEnumerable<ContratacaoService.Domain.PropostaContratavel> Disponiveis { get; set; } = Array.Empty<ContratacaoService.Domain.PropostaContratavel>();
        public Task<bool> ExistsAsync(Guid propostaId, CancellationToken ct = default) => Task.FromResult(Exists);
        public Task<IEnumerable<ContratacaoService.Domain.PropostaContratavel>> GetAllAsync(CancellationToken ct = default) => Task.FromResult(Disponiveis);
        public Task<IEnumerable<ContratacaoService.Domain.PropostaContratavel>> GetAvailableForContractAsync(CancellationToken ct = default) => Task.FromResult(Disponiveis);
        public Task AddAsync(ContratacaoService.Domain.PropostaContratavel entity, CancellationToken ct = default) => Task.CompletedTask;
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(0);
    }

    private sealed class ContratacaoRepoFake : IContratacaoRepository
    {
        public ContratacaoService.Domain.Contratacao? PorProposta { get; set; }
        public ContratacaoService.Domain.Contratacao? PorId { get; set; }
        public List<ContratacaoService.Domain.Contratacao> Adicionados { get; } = new();

        public Task<ContratacaoService.Domain.Contratacao?> GetByPropostaIdAsync(Guid propostaId, CancellationToken ct = default) => Task.FromResult(PorProposta);
        public Task<ContratacaoService.Domain.Contratacao?> GetByIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult(PorId);
        public Task<(IEnumerable<ContratacaoService.Domain.Contratacao> Items, int Total)> GetPagedAsync(int page, int pageSize, DateTimeOffset? dataInicial = null, DateTimeOffset? dataFinal = null, CancellationToken ct = default)
            => Task.FromResult((Items: (IEnumerable<ContratacaoService.Domain.Contratacao>)Adicionados, Total: Adicionados.Count));
        public Task AddAsync(ContratacaoService.Domain.Contratacao entity, CancellationToken ct = default)
        {
            Adicionados.Add(entity);
            PorProposta = entity;
            PorId = entity;
            return Task.CompletedTask;
        }
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(1);
    }

    private static ServiceProvider BuildProvider(Action<PropostaRepoFake>? setupPropostas = null, Action<ContratacaoRepoFake>? setupContratacoes = null)
    {
        var services = new ServiceCollection();
        // Ensure logging for MediatR licensing/logging
        services.AddLogging();
        services.AddApplicationServices();

        var propostas = new PropostaRepoFake();
        setupPropostas?.Invoke(propostas);
        var contratacoes = new ContratacaoRepoFake();
        setupContratacoes?.Invoke(contratacoes);

        services.AddSingleton<IPropostaContratavelRepository>(propostas);
        services.AddSingleton<IContratacaoRepository>(contratacoes);
        services.AddSingleton<IDateTimeProvider>(new FixedClock(new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)));

        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task Mediator_Deve_Executar_ContratarProposta_FluxoFeliz()
    {
        using var provider = BuildProvider(p => p.Exists = true);
        var mediator = provider.GetRequiredService<IMediator>();

        var propostaId = Guid.NewGuid();
        var id = await mediator.Send(new ContratarPropostaCommand(propostaId));

        id.ShouldNotBe(Guid.Empty);
        var repo = (ContratacaoRepoFake)provider.GetRequiredService<IContratacaoRepository>();
        repo.Adicionados.ShouldNotBeEmpty();
        repo.Adicionados[0].PropostaId.ShouldBe(propostaId);
    }

    [Fact]
    public async Task Mediator_Deve_Respeitar_Idempotencia_ContratacaoJaExiste()
    {
        var existente = new ContratacaoService.Domain.Contratacao(Guid.NewGuid(), DateTimeOffset.UtcNow);
        using var provider = BuildProvider(p => p.Exists = true, c => c.PorProposta = existente);
        var mediator = provider.GetRequiredService<IMediator>();

        var id = await mediator.Send(new ContratarPropostaCommand(existente.PropostaId));

        id.ShouldBe(existente.Id);
    }

    [Fact]
    public async Task Mediator_Deve_Lancar_Quando_PropostaNaoDisponivel()
    {
        using var provider = BuildProvider(p => p.Exists = false);
        var mediator = provider.GetRequiredService<IMediator>();

        await Should.ThrowAsync<InvalidOperationException>(() => mediator.Send(new ContratarPropostaCommand(Guid.NewGuid())));
    }

    [Fact]
    public async Task Mediator_Queries_Deve_Retornar_Dados_De_Repositores()
    {
        var proposta = new ContratacaoService.Domain.PropostaContratavel(Guid.NewGuid());
        var contratacao = new ContratacaoService.Domain.Contratacao(Guid.NewGuid(), DateTimeOffset.UtcNow);
        using var provider = BuildProvider(p => p.Disponiveis = new[] { proposta }, c => c.Adicionados.Add(contratacao));
        var mediator = provider.GetRequiredService<IMediator>();

        var listaPropostas = await mediator.Send(new ListarPropostasDisponiveisQuery());
        listaPropostas.Items.ShouldNotBeEmpty();
        listaPropostas.Items.First().PropostaId.ShouldBe(proposta.PropostaId);

        var pagina = await mediator.Send(new ListarContratacoesQuery(1, 10));
        pagina.Total.ShouldBe(1);
        pagina.Items.First().Id.ShouldBe(contratacao.Id);
    }
}
