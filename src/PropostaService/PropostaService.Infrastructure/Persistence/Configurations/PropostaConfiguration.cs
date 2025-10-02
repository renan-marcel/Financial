using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropostaService.Domain;
using PropostaService.Infrastructure.Persistence.Converters;

namespace PropostaService.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configuração da entidade Proposta para Entity Framework Core
/// </summary>
public class PropostaConfiguration : IEntityTypeConfiguration<Proposta>
{
    public void Configure(EntityTypeBuilder<Proposta> builder)
    {
        // Nome da tabela
        builder.ToTable("propostas");

        // Chave primária
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .ValueGeneratedNever()
            .IsRequired();

        // Propriedade NomeCliente
        builder.Property(p => p.NomeCliente)
            .HasColumnName("nome_cliente")
            .HasColumnType("varchar(200)")
            .HasMaxLength(200)
            .IsRequired();

        // Propriedade DocumentoCliente
        builder.Property(p => p.DocumentoCliente)
            .HasColumnName("documento_cliente")
            .HasColumnType("varchar(20)")
            .HasMaxLength(20)
            .IsRequired();

        // Propriedade ValorSeguro com conversor
        builder.Property(p => p.ValorSeguro)
            .HasColumnName("valor_seguro")
            .HasColumnType("decimal(15,2)")
            .HasPrecision(15, 2)
            .HasConversion(new ValorMonetarioConverter())
            .IsRequired();

        // Propriedade Status (Enum)
        builder.Property(p => p.Status)
            .HasColumnName("status")
            .HasColumnType("integer")
            .HasConversion<int>()
            .IsRequired();

        // Índices
        builder.HasIndex(p => p.DocumentoCliente)
            .HasDatabaseName("ix_propostas_documento_cliente");

        builder.HasIndex(p => p.Status)
            .HasDatabaseName("ix_propostas_status");

        builder.HasIndex(p => new { p.DocumentoCliente, p.Status })
            .HasDatabaseName("ix_propostas_documento_status");

        // Configurações adicionais
        builder.Property(p => p.NomeCliente)
            .HasComment("Nome completo do cliente da proposta");

        builder.Property(p => p.DocumentoCliente)
            .HasComment("Documento do cliente (CPF/CNPJ)");

        builder.Property(p => p.ValorSeguro)
            .HasComment("Valor do seguro proposto");

        builder.Property(p => p.Status)
            .HasComment("Status atual da proposta: 0=EmAnalise, 1=Aprovada, 2=Rejeitada");
    }
}