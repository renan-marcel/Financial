using MediatR;

namespace ContratacaoService.Application.Contratacoes;

public sealed record ListarContratacoesQuery(int Page, int PageSize, DateTimeOffset? DataInicial = null, DateTimeOffset? DataFinal = null) : IRequest<ListarContratacoesResult>;

public sealed record ListarContratacoesResult(int Total, IEnumerable<ContratacaoDto> Items);

public sealed record ContratacaoDto(Guid Id, Guid PropostaId, DateTimeOffset DataContratacao);