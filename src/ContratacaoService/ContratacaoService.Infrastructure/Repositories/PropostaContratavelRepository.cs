using ContratacaoService.Application.Abstractions;
using ContratacaoService.Domain;
using ContratacaoService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ContratacaoService.Infrastructure.Repositories;

public class PropostaContratavelRepository : IPropostaContratavelRepository
{
    private readonly ContratacaoDbContext _ctx;

    public PropostaContratavelRepository(ContratacaoDbContext ctx) => _ctx = ctx;

    public Task<bool> ExistsAsync(Guid propostaId, CancellationToken ct = default)
        => _ctx.PropostasContrataveis.AsNoTracking().AnyAsync(x => x.PropostaId == propostaId, ct);

    public async Task<IEnumerable<PropostaContratavel>> GetAllAsync(CancellationToken ct = default)
        => await _ctx.PropostasContrataveis.AsNoTracking().ToListAsync(ct);

    public async Task<IEnumerable<PropostaContratavel>> GetAvailableForContractAsync(CancellationToken ct = default)
    => await _ctx.PropostasContrataveis
            .AsNoTracking()
            .Where(pc => !_ctx.Contratacoes.Any(c => c.PropostaId == pc.PropostaId))
            .ToListAsync(ct);

    public async Task AddAsync(PropostaContratavel entity, CancellationToken ct = default)
        => await _ctx.PropostasContrataveis.AddAsync(entity, ct);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _ctx.SaveChangesAsync(ct);
}
