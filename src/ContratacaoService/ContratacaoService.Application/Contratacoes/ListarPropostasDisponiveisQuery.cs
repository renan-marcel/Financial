using MediatR;

namespace ContratacaoService.Application.Contratacoes;

public sealed record ListarPropostasDisponiveisQuery : IRequest<ListarPropostasDisponiveisResult>;

public sealed record ListarPropostasDisponiveisResult(IEnumerable<PropostaContratavelDto> Items);

public sealed record PropostaContratavelDto(Guid Id, Guid PropostaId);