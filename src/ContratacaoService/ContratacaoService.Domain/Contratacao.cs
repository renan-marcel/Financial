using SharedKernel.Abstractions;

namespace ContratacaoService.Domain;

public class Contratacao : Entity<Guid>
{
    public Guid PropostaId { get; private set; }
    public DateTimeOffset DataCriacao { get; private set; }

    private Contratacao() : base(Guid.NewGuid()) { }

    public Contratacao(Guid propostaId, DateTimeOffset dataCriacao) : base(Guid.NewGuid())
    {
        if (propostaId == Guid.Empty)
            throw new ArgumentException("PropostaId inválido", nameof(propostaId));

        PropostaId = propostaId;
        DataCriacao = dataCriacao;
    }
}
