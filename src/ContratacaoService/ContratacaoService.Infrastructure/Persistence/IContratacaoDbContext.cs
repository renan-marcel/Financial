using ContratacaoService.Domain;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Abstractions.Persistance;

namespace ContratacaoService.Infrastructure.Persistence;

public interface IContratacaoDbContext : IBaseDbContext
{
    DbSet<Contratacao> Contratacoes { get; set; }
    DbSet<PropostaContratavel> PropostasContrataveis { get; set; }
}
