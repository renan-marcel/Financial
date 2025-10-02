using SharedKernel.Abstractions;

namespace ContratacaoService.Domain;

public class PropostaContratavel : Entity<Guid>
{
    public Guid PropostaId { get; private set; }

    private PropostaContratavel() : base(Guid.NewGuid()) { }

    public PropostaContratavel(Guid propostaId) : base(Guid.NewGuid())
    {
        PropostaId = propostaId != Guid.Empty ? propostaId : throw new ArgumentException("PropostaId inválido");
    }
}
