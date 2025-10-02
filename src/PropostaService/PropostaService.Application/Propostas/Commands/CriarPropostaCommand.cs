using MediatR;
using SharedKernel.ValueObjects;

namespace PropostaService.Application.Propostas.Commands;

public sealed record CriarPropostaCommand(string NomeCliente, string DocumentoCliente, ValorMonetario ValorSeguro) : IRequest<Guid>;
