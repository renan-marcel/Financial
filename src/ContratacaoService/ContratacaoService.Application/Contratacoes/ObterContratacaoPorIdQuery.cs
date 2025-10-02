using MediatR;

namespace ContratacaoService.Application.Contratacoes;

public sealed record ObterContratacaoPorIdQuery(Guid Id) : IRequest<ContratacaoDto?>;