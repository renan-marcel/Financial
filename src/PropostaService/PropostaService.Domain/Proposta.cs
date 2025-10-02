using SharedKernel.Abstractions;
using SharedKernel.ValueObjects;

namespace PropostaService.Domain;

public class Proposta : Entity<Guid>
{
    public string NomeCliente { get; private set; }
    public string DocumentoCliente { get; private set; }
    public ValorMonetario ValorSeguro { get; private set; }
    public PropostaStatus Status { get; private set; }
    public Guid UserId { get; set; }
    public DateTimeOffset DataCriacao { get; private set; }

    private Proposta() : base(Guid.NewGuid()) { }

    public Proposta(Guid id, string nomeCliente, string documentoCliente, ValorMonetario valorSeguro, DateTimeOffset dataCriacao) : base(id)
    {
        NomeCliente = !string.IsNullOrWhiteSpace(nomeCliente) ? nomeCliente : throw new ArgumentException("Nome inválido");
        DocumentoCliente = !string.IsNullOrWhiteSpace(documentoCliente) ? documentoCliente : throw new ArgumentException("Documento inválido");
        if (valorSeguro <= 0) throw new ArgumentOutOfRangeException(nameof(valorSeguro));
        ValorSeguro = valorSeguro;
        Status = PropostaStatus.EmAnalise;
        DataCriacao = dataCriacao;
    }

    public void Aprovar()
    {
        if (Status != PropostaStatus.EmAnalise)
            throw new InvalidOperationException("Somente propostas em análise podem ser aprovadas.");
        Status = PropostaStatus.Aprovada;
    }

    public void Rejeitar()
    {
        if (Status != PropostaStatus.EmAnalise)
            throw new InvalidOperationException("Somente propostas em análise podem ser rejeitadas.");
        Status = PropostaStatus.Rejeitada;
    }

    public void AlterarStatus(PropostaStatus novoStatus)
    {
        if (Status == novoStatus) return;
        switch (novoStatus)
        {
            case PropostaStatus.Aprovada:
                Aprovar();
                break;
            case PropostaStatus.Rejeitada:
                Rejeitar();
                break;
            case PropostaStatus.EmAnalise:
                throw new InvalidOperationException("Não é permitido voltar para Em Análise.");
            default:
                throw new ArgumentOutOfRangeException(nameof(novoStatus));
        }
    }
}
