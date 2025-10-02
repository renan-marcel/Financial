using Microsoft.EntityFrameworkCore;
using PropostaService.Application.Abstractions;
using PropostaService.Domain;
using PropostaService.Infrastructure.Persistence;

namespace PropostaService.Infrastructure.Repositories;

public class PropostaRepository : IPropostaRepository
{
    private readonly PropostaDbContext _ctx;
    public PropostaRepository(PropostaDbContext ctx) => _ctx = ctx;

    public Task<Proposta?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _ctx.Propostas.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task AddAsync(Proposta proposta, CancellationToken ct = default)
        => await _ctx.Propostas.AddAsync(proposta, ct);

    public Task UpdateAsync(Proposta proposta, CancellationToken ct = default)
    {
        _ctx.Propostas.Update(proposta);
        return Task.CompletedTask;
    }

    public async Task<(IReadOnlyList<Proposta> Items, int TotalCount)> ListAsync(int page, int pageSize, DateTimeOffset? dataInicial = null, DateTimeOffset? dataFinal = null, CancellationToken ct = default)
    {
        var query = _ctx.Propostas.AsNoTracking().AsQueryable();

        if (dataInicial.HasValue)
            query = query.Where(p => p.DataCriacao >= dataInicial.Value);
        if (dataFinal.HasValue)
            query = query.Where(p => p.DataCriacao <= dataFinal.Value);

        query = query.OrderBy(p => p.NomeCliente);

        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _ctx.SaveChangesAsync(ct);
}
