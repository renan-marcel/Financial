using ContratacaoService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContratacaoService.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuração da entidade PropostaContratavel para Entity Framework Core
/// </summary>
public class PropostaContratavelConfiguration : IEntityTypeConfiguration<PropostaContratavel>
{
    public void Configure(EntityTypeBuilder<PropostaContratavel> builder)
    {
        // Nome da tabela
        builder.ToTable("propostas_contrataveis");

        // Chave primária
        builder.HasKey(pc => pc.Id);
        builder.Property(pc => pc.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .ValueGeneratedNever()
            .IsRequired();

        // Propriedade PropostaId
        builder.Property(pc => pc.PropostaId)
            .HasColumnName("proposta_id")
            .HasColumnType("uuid")
            .IsRequired();

        // Índices
        builder.HasIndex(pc => pc.PropostaId)
            .IsUnique()
            .HasDatabaseName("ix_propostas_contrataveis_proposta_id_unique");

        // Configurações adicionais
        builder.Property(pc => pc.PropostaId)
            .HasComment("ID da proposta aprovada disponível para contratação");
    }
}