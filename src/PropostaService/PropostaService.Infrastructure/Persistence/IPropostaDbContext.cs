using Microsoft.EntityFrameworkCore;
using PropostaService.Domain;
using SharedKernel.Abstractions.Persistance;

namespace PropostaService.Infrastructure.Persistence;

public interface IPropostaDbContext : IBaseDbContext
{
    DbSet<Proposta> Propostas { get; set; }
}
