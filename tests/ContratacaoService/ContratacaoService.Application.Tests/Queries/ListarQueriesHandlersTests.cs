using ContratacaoService.Application.Abstractions;
using ContratacaoService.Application.Contratacoes;
using Shouldly;

namespace ContratacaoService.Application.Tests.Queries;

public class ListarQueriesHandlersTests
{
    private sealed class FakeContratacaoRepo : IContratacaoRepository
    {
        public (IEnumerable<ContratacaoService.Domain.Contratacao>, int) Page { get; set; } = (Array.Empty<ContratacaoService.Domain.Contratacao>(), 0);
        public Task<ContratacaoService.Domain.Contratacao?> GetByPropostaIdAsync(Guid propostaId, CancellationToken ct = default) => Task.FromResult<ContratacaoService.Domain.Contratacao?>(null);
        public Task<ContratacaoService.Domain.Contratacao?> GetByIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult<ContratacaoService.Domain.Contratacao?>(null);
        public Task<(IEnumerable<ContratacaoService.Domain.Contratacao> Items, int Total)> GetPagedAsync(int page, int pageSize, DateTimeOffset? dataInicial = null, DateTimeOffset? dataFinal = null, CancellationToken ct = default) => Task.FromResult((Page.Item1, Page.Item2));
        public Task AddAsync(ContratacaoService.Domain.Contratacao entity, CancellationToken ct = default) => Task.CompletedTask;
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(0);
    }

    private sealed class FakePropostaRepo : IPropostaContratavelRepository
    {
        public IEnumerable<ContratacaoService.Domain.PropostaContratavel> Items { get; set; } = Array.Empty<ContratacaoService.Domain.PropostaContratavel>();
        public Task<bool> ExistsAsync(Guid propostaId, CancellationToken ct = default) => Task.FromResult(false);
        public Task<IEnumerable<ContratacaoService.Domain.PropostaContratavel>> GetAllAsync(CancellationToken ct = default) => Task.FromResult(Items);
        public Task<IEnumerable<ContratacaoService.Domain.PropostaContratavel>> GetAvailableForContractAsync(CancellationToken ct = default) => Task.FromResult(Items);
        public Task AddAsync(ContratacaoService.Domain.PropostaContratavel entity, CancellationToken ct = default) => Task.CompletedTask;
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(0);
    }

    [Fact]
    public async Task ListarContratacoes_Deve_Retornar_Pagina()
    {
        var items = new[] { new ContratacaoService.Domain.Contratacao(Guid.NewGuid(), DateTimeOffset.UtcNow) };
        var repo = new FakeContratacaoRepo { Page = (items, 1) };
        var sut = new ListarContratacoesQueryHandler(repo);

        var result = await sut.Handle(new ListarContratacoesQuery(1, 10, DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1)), CancellationToken.None);

        result.Total.ShouldBe(1);
        result.Items.ShouldNotBeEmpty();
        result.Items.First().Id.ShouldBe(items[0].Id);
    }

    [Fact]
    public async Task ListarPropostasDisponiveis_Deve_Retornar_Itens()
    {
        var items = new[] { new ContratacaoService.Domain.PropostaContratavel(Guid.NewGuid()) };
        var repo = new FakePropostaRepo { Items = items };
        var sut = new ListarPropostasDisponiveisQueryHandler(repo);

        var result = await sut.Handle(new ListarPropostasDisponiveisQuery(), CancellationToken.None);

        result.Items.ShouldNotBeEmpty();
        result.Items.First().PropostaId.ShouldBe(items[0].PropostaId);
    }
}
