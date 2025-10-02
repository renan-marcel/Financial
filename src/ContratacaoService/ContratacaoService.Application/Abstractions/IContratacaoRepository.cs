using ContratacaoService.Domain;

namespace ContratacaoService.Application.Abstractions;

public interface IContratacaoRepository
{
    Task<Contratacao?> GetByPropostaIdAsync(Guid propostaId, CancellationToken ct = default);
    Task<Contratacao?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<(IEnumerable<Contratacao> Items, int Total)> GetPagedAsync(int page, int pageSize, DateTimeOffset? dataInicial = null, DateTimeOffset? dataFinal = null, CancellationToken ct = default);
    Task AddAsync(Contratacao entity, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
