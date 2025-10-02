using MediatR;
using PropostaService.Domain;

namespace PropostaService.Application.Propostas.Queries;

public sealed record ListarPropostasQuery(int Page, int PageSize, DateTimeOffset? DataInicial = null, DateTimeOffset? DataFinal = null) : IRequest<(IReadOnlyList<Proposta> Items, int TotalCount)>;
