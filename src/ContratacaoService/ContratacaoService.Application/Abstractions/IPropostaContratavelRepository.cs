using ContratacaoService.Domain;

namespace ContratacaoService.Application.Abstractions;

public interface IPropostaContratavelRepository
{
    Task<bool> ExistsAsync(Guid propostaId, CancellationToken ct = default);
    Task<IEnumerable<PropostaContratavel>> GetAllAsync(CancellationToken ct = default);
    Task<IEnumerable<PropostaContratavel>> GetAvailableForContractAsync(CancellationToken ct = default);
    Task AddAsync(PropostaContratavel entity, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
