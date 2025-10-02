using PropostaService.Application.Abstractions;
using PropostaService.Application.Propostas.Queries;
using PropostaService.Domain;
using Shouldly;

namespace PropostaService.Application.Tests.Queries;

public class QueriesHandlersTests
{
    private sealed class FakeRepo : IPropostaRepository
    {
        public Proposta? ToReturn { get; set; }
        public (IReadOnlyList<Proposta>, int) ListToReturn { get; set; } = (Array.Empty<Proposta>(), 0);
        public Task AddAsync(Proposta proposta, CancellationToken ct = default) => Task.CompletedTask;
        public Task<Proposta?> GetByIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult(ToReturn);
        public Task UpdateAsync(Proposta proposta, CancellationToken ct = default) => Task.CompletedTask;
        public Task<(IReadOnlyList<Proposta> Items, int TotalCount)> ListAsync(int page, int pageSize, DateTimeOffset? dataInicial = null, DateTimeOffset? dataFinal = null, CancellationToken ct = default)
            => Task.FromResult((ListToReturn.Item1, ListToReturn.Item2));
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(0);
    }

    [Fact]
    public async Task ObterPropostaPorId_DeveRetornar_Repositorio()
    {
        var expected = new Proposta(Guid.NewGuid(), "Fulano", "123", SharedKernel.ValueObjects.ValorMonetario.Criar(10), DateTimeOffset.UtcNow);
        var repo = new FakeRepo { ToReturn = expected };
        var sut = new ObterPropostaPorIdQueryHandler(repo);

        var res = await sut.Handle(new ObterPropostaPorIdQuery(expected.Id), CancellationToken.None);

        res.ShouldBe(expected);
    }

    [Fact]
    public async Task ListarPropostas_DeveRetornarPagina()
    {
        var itens = new[] { new Proposta(Guid.NewGuid(), "A", "1", SharedKernel.ValueObjects.ValorMonetario.Criar(10), DateTimeOffset.UtcNow) };
        var repo = new FakeRepo { ListToReturn = (itens, 1) };
        var sut = new ListarPropostasQueryHandler(repo);

        var (items, total) = await sut.Handle(new ListarPropostasQuery(1, 10, DateTimeOffset.UtcNow.AddDays(-7), DateTimeOffset.UtcNow), CancellationToken.None);

        items.ShouldBe(itens);
        total.ShouldBe(1);
    }
}
