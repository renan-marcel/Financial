using PropostaService.Application.Abstractions;
using PropostaService.Application.Propostas.Commands;
using PropostaService.Domain;
using SharedKernel.ValueObjects;
using Shouldly;

namespace PropostaService.Application.Tests.Handlers;

public class AlterarStatusPropostaCommandHandlerTests
{
    private sealed class FakeRepo : IPropostaRepository
    {
        public Proposta? Stored { get; set; }
        public int SaveChangesCalls { get; private set; }
        public Task AddAsync(Proposta proposta, CancellationToken ct = default) => Task.CompletedTask;
        public Task<Proposta?> GetByIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult(Stored);
        public Task UpdateAsync(Proposta proposta, CancellationToken ct = default)
        {
            Stored = proposta;
            return Task.CompletedTask;
        }
        public Task<(IReadOnlyList<Proposta> Items, int TotalCount)> ListAsync(int page, int pageSize, DateTimeOffset? dataInicial = null, DateTimeOffset? dataFinal = null, CancellationToken ct = default)
            => Task.FromResult(((IReadOnlyList<Proposta>)Array.Empty<Proposta>(), 0));
        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            SaveChangesCalls++;
            return Task.FromResult(1);
        }
    }

    private sealed class StubPublisher : IEventPublisher
    {
        public object? LastEvent { get; private set; }
        public string? LastRoutingKey { get; private set; }
        public Task PublishAsync<T>(T @event, string routingKey, CancellationToken ct = default)
        {
            LastEvent = @event!;
            LastRoutingKey = routingKey;
            return Task.CompletedTask;
        }
    }

    private static Proposta NovaPropostaEmAnalise()
    {
        var id = Guid.NewGuid();
        return new Proposta(id, "Fulano", "123", ValorMonetario.Criar(1000m), DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task Handle_DeveAprovarEPublicarEvento()
    {
        var repo = new FakeRepo { Stored = NovaPropostaEmAnalise() };
        var publisher = new StubPublisher();
        var sut = new AlterarStatusPropostaCommandHandler(repo, publisher);

        await sut.Handle(new AlterarStatusPropostaCommand(repo.Stored!.Id, PropostaStatus.Aprovada), CancellationToken.None);

        repo.Stored!.Status.ShouldBe(PropostaStatus.Aprovada);
        publisher.LastEvent.ShouldNotBeNull();
        publisher.LastRoutingKey.ShouldBe("contratacao-proposta-aprovada");
    }

    [Fact]
    public async Task Handle_DeveRejeitarESemPublicarEvento()
    {
        var repo = new FakeRepo { Stored = NovaPropostaEmAnalise() };
        var publisher = new StubPublisher();
        var sut = new AlterarStatusPropostaCommandHandler(repo, publisher);

        await sut.Handle(new AlterarStatusPropostaCommand(repo.Stored!.Id, PropostaStatus.Rejeitada), CancellationToken.None);

        repo.Stored!.Status.ShouldBe(PropostaStatus.Rejeitada);
        publisher.LastEvent.ShouldBeNull();
    }

    [Fact]
    public async Task Handle_PropostaNaoEncontrada_DeveLancarKeyNotFoundException()
    {
        var repo = new FakeRepo { Stored = null };
        var publisher = new StubPublisher();
        var sut = new AlterarStatusPropostaCommandHandler(repo, publisher);

        await Should.ThrowAsync<KeyNotFoundException>(() => sut.Handle(new AlterarStatusPropostaCommand(Guid.NewGuid(), PropostaStatus.Aprovada), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_JaAprovada_AlterarParaAprovada_NaoPublicaDuplicado()
    {
        var proposta = NovaPropostaEmAnalise();
        proposta.Aprovar();
        var repo = new FakeRepo { Stored = proposta };
        var publisher = new StubPublisher();
        var sut = new AlterarStatusPropostaCommandHandler(repo, publisher);

        await sut.Handle(new AlterarStatusPropostaCommand(proposta.Id, PropostaStatus.Aprovada), CancellationToken.None);

        // status segue aprovado, mas sem novo evento
        repo.Stored!.Status.ShouldBe(PropostaStatus.Aprovada);
        publisher.LastEvent.ShouldBeNull();
    }
}
