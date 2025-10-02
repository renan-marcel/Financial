using Microsoft.EntityFrameworkCore;
using PropostaService.Domain;
using PropostaService.Infrastructure.Persistence.Configurations;

namespace PropostaService.Infrastructure.Persistence;

public class PropostaDbContext : DbContext, IPropostaDbContext
{
    public PropostaDbContext(DbContextOptions<PropostaDbContext> options) : base(options) { }

    public DbSet<Proposta> Propostas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplicar configurações das entidades
        modelBuilder.ApplyConfiguration(new PropostaConfiguration());

        // Configurações globais do schema
        modelBuilder.HasDefaultSchema("public");

        // Configurações de convenções para PostgreSQL
        ConfigurePostgreSqlConventions(modelBuilder);
    }

    private static void ConfigurePostgreSqlConventions(ModelBuilder modelBuilder)
    {
        // Configurar nomes de tabelas e colunas em snake_case (já configurado nas entity configs)
        // Configurar timezone padrão para campos de data
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                // Configurar DateTimeOffset para usar timezone UTC
                if (property.ClrType == typeof(DateTimeOffset) ||
                    property.ClrType == typeof(DateTimeOffset?))
                {
                    if (string.IsNullOrEmpty(property.GetColumnType()))
                    {
                        property.SetColumnType("timestamptz");
                    }
                }

                // Configurar DateTime para usar timestamp sem timezone
                if (property.ClrType == typeof(DateTime) ||
                    property.ClrType == typeof(DateTime?))
                {
                    if (string.IsNullOrEmpty(property.GetColumnType()))
                    {
                        property.SetColumnType("timestamp");
                    }
                }
            }
        }
    }
}
