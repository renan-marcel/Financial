using ContratacaoService.Application.Abstractions;
using ContratacaoService.Application.Contratacoes;
using Shouldly;

namespace ContratacaoService.Application.Tests.Queries;

public class ObterContratacaoPorIdQueryHandlerTests
{
    private sealed class FakeRepo : IContratacaoRepository
    {
        public ContratacaoService.Domain.Contratacao? Entity { get; set; }
        public Task<ContratacaoService.Domain.Contratacao?> GetByPropostaIdAsync(Guid propostaId, CancellationToken ct = default) => Task.FromResult<ContratacaoService.Domain.Contratacao?>(null);
        public Task<ContratacaoService.Domain.Contratacao?> GetByIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult(Entity);
        public Task<(IEnumerable<ContratacaoService.Domain.Contratacao> Items, int Total)> GetPagedAsync(int page, int pageSize, DateTimeOffset? dataInicial = null, DateTimeOffset? dataFinal = null, CancellationToken ct = default) => Task.FromResult(((IEnumerable<ContratacaoService.Domain.Contratacao>)Array.Empty<ContratacaoService.Domain.Contratacao>(), 0));
        public Task AddAsync(ContratacaoService.Domain.Contratacao entity, CancellationToken ct = default) => Task.CompletedTask;
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => Task.FromResult(0);
    }

    [Fact]
    public async Task Deve_Retornar_Dto_Quando_Encontrado()
    {
        var entity = new ContratacaoService.Domain.Contratacao(Guid.NewGuid(), DateTimeOffset.UtcNow);
        var repo = new FakeRepo { Entity = entity };
        var sut = new ObterContratacaoPorIdQueryHandler(repo);

        var dto = await sut.Handle(new ObterContratacaoPorIdQuery(entity.Id), CancellationToken.None);

        dto.ShouldNotBeNull();
        dto!.Id.ShouldBe(entity.Id);
        dto.PropostaId.ShouldBe(entity.PropostaId);
    }

    [Fact]
    public async Task Deve_Retornar_Null_Quando_NaoEncontrado()
    {
        var repo = new FakeRepo { Entity = null };
        var sut = new ObterContratacaoPorIdQueryHandler(repo);

        var dto = await sut.Handle(new ObterContratacaoPorIdQuery(Guid.NewGuid()), CancellationToken.None);

        dto.ShouldBeNull();
    }
}
