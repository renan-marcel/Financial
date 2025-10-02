using ContratacaoService.Application.Abstractions;
using ContratacaoService.Domain;
using ContratacaoService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ContratacaoService.Infrastructure.Repositories;

public class ContratacaoRepository : IContratacaoRepository
{
    private readonly ContratacaoDbContext _ctx;
    public ContratacaoRepository(ContratacaoDbContext ctx) => _ctx = ctx;

    public Task<Contratacao?> GetByPropostaIdAsync(Guid propostaId, CancellationToken ct = default)
        => _ctx.Contratacoes.AsNoTracking().FirstOrDefaultAsync(x => x.PropostaId == propostaId, ct);

    public Task<Contratacao?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _ctx.Contratacoes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<(IEnumerable<Contratacao> Items, int Total)> GetPagedAsync(int page, int pageSize, DateTimeOffset? dataInicial = null, DateTimeOffset? dataFinal = null, CancellationToken ct = default)
    {
        var query = _ctx.Contratacoes.AsNoTracking().AsQueryable();

        if (dataInicial.HasValue)
            query = query.Where(x => x.DataCriacao >= dataInicial.Value);
        if (dataFinal.HasValue)
            query = query.Where(x => x.DataCriacao <= dataFinal.Value);

        query = query.OrderByDescending(x => x.DataCriacao);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(Contratacao entity, CancellationToken ct = default)
        => await _ctx.Contratacoes.AddAsync(entity, ct);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _ctx.SaveChangesAsync(ct);
}
