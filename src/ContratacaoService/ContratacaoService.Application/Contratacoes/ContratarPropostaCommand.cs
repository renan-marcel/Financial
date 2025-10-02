using MediatR;

namespace ContratacaoService.Application.Contratacoes;

public sealed record ContratarPropostaCommand(Guid PropostaId) : IRequest<Guid>;
