using ContratacaoService.Application.Abstractions;
using ContratacaoService.Application.Contratacoes;
using SharedKernel.Abstractions.Clock;
using Shouldly;

namespace ContratacaoService.Application.Tests.Handlers;

public class ContratarPropostaCommandHandlerTests
{
    private sealed class FakePropostaRepo : IPropostaContratavelRepository
    {
        public bool Exists { get; set; }
        public Task<bool> ExistsAsync(Guid propostaId, CancellationToken ct = default) => Task.FromResult(Exists);
        public Task<IEnumerable<ContratacaoService.Domain.PropostaContratavel>> GetAllAsync(CancellationToken ct = default) => Task.FromResult<IEnumerable<ContratacaoService.Domain.PropostaContratavel>>(Array.Empty<ContratacaoService.Domain.PropostaContratavel>());
        public Task<IEnumerable<ContratacaoService.Domain.PropostaContratavel>> GetAvailableForContractAsync(CancellationToken ct = default) => Task.FromResult<IEnumerable<ContratacaoService.Domain.PropostaContratavel>>(Array.Empty<ContratacaoService.Domain.PropostaContratavel>());
        public Task AddAsync(ContratacaoService.Domain.PropostaContratavel entity, CancellationToken ct = default) => Task.CompletedTask;
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(0);
    }

    private sealed class FakeContratacaoRepo : IContratacaoRepository
    {
        public ContratacaoService.Domain.Contratacao? ByProposta { get; set; }
        public ContratacaoService.Domain.Contratacao? ById { get; set; }
        public Task<ContratacaoService.Domain.Contratacao?> GetByPropostaIdAsync(Guid propostaId, CancellationToken ct = default) => Task.FromResult(ByProposta);
        public Task<ContratacaoService.Domain.Contratacao?> GetByIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult(ById);
        public Task<(IEnumerable<ContratacaoService.Domain.Contratacao> Items, int Total)> GetPagedAsync(int page, int pageSize, DateTimeOffset? dataInicial = null, DateTimeOffset? dataFinal = null, CancellationToken ct = default) => Task.FromResult(((IEnumerable<ContratacaoService.Domain.Contratacao>)Array.Empty<ContratacaoService.Domain.Contratacao>(), 0));
        public Task AddAsync(ContratacaoService.Domain.Contratacao entity, CancellationToken ct = default) { ById = entity; ByProposta = entity; return Task.CompletedTask; }
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(1);
    }

    private sealed class FixedClock : IDateTimeProvider { public DateTime UtcNow { get; } = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc); }

    [Fact]
    public async Task Handle_PropostaNaoDisponivel_DeveLancar()
    {
        var propostas = new FakePropostaRepo { Exists = false };
        var contras = new FakeContratacaoRepo();
        var sut = new ContratarPropostaCommandHandler(propostas, contras, new FixedClock());

        await Should.ThrowAsync<InvalidOperationException>(() => sut.Handle(new ContratarPropostaCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ContratacaoJaExistente_DeveRetornarIdExistente()
    {
        var propostaId = Guid.NewGuid();
        var propostas = new FakePropostaRepo { Exists = true };
        var contras = new FakeContratacaoRepo { ByProposta = new ContratacaoService.Domain.Contratacao(propostaId, DateTimeOffset.UtcNow) };
        var sut = new ContratarPropostaCommandHandler(propostas, contras, new FixedClock());

        var id = await sut.Handle(new ContratarPropostaCommand(propostaId), CancellationToken.None);

        id.ShouldBe(contras.ByProposta!.Id);
    }

    [Fact]
    public async Task Handle_DeveCriarContratacao_QuandoNaoExistente()
    {
        var propostaId = Guid.NewGuid();
        var propostas = new FakePropostaRepo { Exists = true };
        var contras = new FakeContratacaoRepo();
        var sut = new ContratarPropostaCommandHandler(propostas, contras, new FixedClock());

        var id = await sut.Handle(new ContratarPropostaCommand(propostaId), CancellationToken.None);

        id.ShouldNotBe(Guid.Empty);
        contras.ByProposta.ShouldNotBeNull();
        contras.ByProposta!.PropostaId.ShouldBe(propostaId);
    }
}
