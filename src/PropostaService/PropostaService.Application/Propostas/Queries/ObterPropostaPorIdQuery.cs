using MediatR;
using PropostaService.Domain;

namespace PropostaService.Application.Propostas.Queries;

public sealed record ObterPropostaPorIdQuery(Guid Id) : IRequest<Proposta?>;
