using PropostaService.Domain;

namespace PropostaService.Application.Abstractions;

public interface IPropostaRepository
{
    Task<Proposta?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Proposta proposta, CancellationToken ct = default);
    Task UpdateAsync(Proposta proposta, CancellationToken ct = default);
    Task<(IReadOnlyList<Proposta> Items, int TotalCount)> ListAsync(int page, int pageSize, DateTimeOffset? dataInicial = null, DateTimeOffset? dataFinal = null, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
