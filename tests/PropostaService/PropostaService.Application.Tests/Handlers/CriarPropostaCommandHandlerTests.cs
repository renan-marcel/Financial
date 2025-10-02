using Bogus;
using PropostaService.Application.Abstractions;
using PropostaService.Application.Propostas.Commands;
using PropostaService.Domain;
using SharedKernel.Abstractions.Clock;
using SharedKernel.ValueObjects;
using Shouldly;
using SharedKernel.Abstractions.Identity;

namespace PropostaService.Application.Tests.Handlers;

public class CriarPropostaCommandHandlerTests
{
    private sealed class FakeRepo : IPropostaRepository
    {
        public Proposta? Added { get; private set; }
        public int SaveChangesCalls { get; private set; }
        public Task AddAsync(Proposta proposta, CancellationToken ct = default)
        {
            Added = proposta;
            return Task.CompletedTask;
        }
        public Task<Proposta?> GetByIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult<Proposta?>(null);
        public Task UpdateAsync(Proposta proposta, CancellationToken ct = default) => Task.CompletedTask;
        public Task<(IReadOnlyList<Proposta> Items, int TotalCount)> ListAsync(int page, int pageSize, DateTimeOffset? dataInicial = null, DateTimeOffset? dataFinal = null, CancellationToken ct = default)
            => Task.FromResult(((IReadOnlyList<Proposta>)Array.Empty<Proposta>(), 0));
        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            SaveChangesCalls++;
            return Task.FromResult(1);
        }
    }

    private sealed class FixedClock : IDateTimeProvider
    {
        public DateTime UtcNow { get; }
        public FixedClock(DateTime utcNow) => UtcNow = utcNow;
    }

    private sealed class FakeCurrentUser : ICurrentUser
    {
        public bool IsAuthenticated { get; set; } = true;
        public Guid UserId { get; set; } = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    }

    [Fact]
    public async Task Handle_DevePersistirPropostaERetornarId()
    {
        var faker = new Faker("pt_BR");
        var nome = faker.Person.FullName;
        var doc = faker.Random.ReplaceNumbers("##############");
        var valor = ValorMonetario.Criar(1500m);
        var clock = new FixedClock(new DateTime(2025, 1, 2, 3, 4, 5, DateTimeKind.Utc));
        var repo = new FakeRepo();
        var current = new FakeCurrentUser();
        var sut = new CriarPropostaCommandHandler(repo, clock, current);

        var id = await sut.Handle(new CriarPropostaCommand(nome, doc, valor), CancellationToken.None);

        id.ShouldNotBe(Guid.Empty);
        repo.Added.ShouldNotBeNull();
        repo.Added!.Id.ShouldBe(id);
        repo.Added!.NomeCliente.ShouldBe(nome);
        repo.Added!.DocumentoCliente.ShouldBe(doc);
        ((decimal)repo.Added!.ValorSeguro).ShouldBe((decimal)valor);
        repo.Added!.DataCriacao.ShouldBe(clock.UtcNow);
        repo.Added!.UserId.ShouldBe(current.UserId);
        repo.SaveChangesCalls.ShouldBe(1);
    }
}
