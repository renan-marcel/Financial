using ContratacaoService.Application.Abstractions;
using ContratacaoService.Domain;
using MediatR;
using SharedKernel.Abstractions.Clock;

namespace ContratacaoService.Application.Contratacoes;

public sealed class ContratarPropostaCommandHandler : IRequestHandler<ContratarPropostaCommand, Guid>
{
    private readonly IPropostaContratavelRepository _propostas;
    private readonly IContratacaoRepository _contratacoes;
    private readonly IDateTimeProvider _clock;

    public ContratarPropostaCommandHandler(
        IPropostaContratavelRepository propostas,
        IContratacaoRepository contratacoes,
        IDateTimeProvider clock)
    {
        _propostas = propostas;
        _contratacoes = contratacoes;
        _clock = clock;
    }

    public async Task<Guid> Handle(ContratarPropostaCommand request, CancellationToken cancellationToken)
    {
        var existeProposta = await _propostas.ExistsAsync(request.PropostaId, cancellationToken);
        if (!existeProposta)
            throw new InvalidOperationException("Proposta não está apta a contratação.");

        var existente = await _contratacoes.GetByPropostaIdAsync(request.PropostaId, cancellationToken);
        if (existente is not null)
            return existente.Id; // idempotência

        var agora = new DateTimeOffset(_clock.UtcNow);
        var entidade = new Contratacao(request.PropostaId, agora);
        await _contratacoes.AddAsync(entidade, cancellationToken);
        await _contratacoes.SaveChangesAsync(cancellationToken);
        return entidade.Id;
    }
}
