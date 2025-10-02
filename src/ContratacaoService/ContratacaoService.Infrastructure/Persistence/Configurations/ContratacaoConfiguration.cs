using ContratacaoService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContratacaoService.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuração da entidade Contratacao para Entity Framework Core
/// </summary>
public class ContratacaoConfiguration : IEntityTypeConfiguration<Contratacao>
{
    public void Configure(EntityTypeBuilder<Contratacao> builder)
    {
        // Nome da tabela
        builder.ToTable("contratacoes");

        // Chave primária
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .ValueGeneratedNever()
            .IsRequired();

        // Propriedade PropostaId
        builder.Property(c => c.PropostaId)
            .HasColumnName("proposta_id")
            .HasColumnType("uuid")
            .IsRequired();

        // Propriedade DataContratacao
        builder.Property(c => c.DataCriacao)
            .HasColumnName("data_contratacao")
            .HasColumnType("timestamptz")
            .IsRequired();

        // Índices
        builder.HasIndex(c => c.PropostaId)
            .IsUnique()
            .HasDatabaseName("ix_contratacoes_proposta_id_unique");

        builder.HasIndex(c => c.DataCriacao)
            .HasDatabaseName("ix_contratacoes_data_contratacao");

        // Relacionamento com PropostaContratavel (1:1)
        builder.HasOne<PropostaContratavel>()
            .WithMany()
            .HasForeignKey(c => c.PropostaId)
            .HasPrincipalKey(pc => pc.PropostaId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_contratacoes_propostas_contrataveis");

        // Configurações adicionais
        builder.Property(c => c.PropostaId)
            .HasComment("ID da proposta que foi contratada");

        builder.Property(c => c.DataCriacao)
            .HasComment("Data e hora da contratação com timezone UTC");
    }
}