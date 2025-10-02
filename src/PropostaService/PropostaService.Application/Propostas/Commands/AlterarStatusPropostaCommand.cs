using MediatR;
using PropostaService.Domain;

namespace PropostaService.Application.Propostas.Commands;

public sealed record AlterarStatusPropostaCommand(Guid Id, PropostaStatus NovoStatus) : IRequest;
