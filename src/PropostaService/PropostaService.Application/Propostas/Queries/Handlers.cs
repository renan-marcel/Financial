using MediatR;
using PropostaService.Application.Abstractions;
using PropostaService.Domain;

namespace PropostaService.Application.Propostas.Queries;

public sealed class ObterPropostaPorIdQueryHandler : IRequestHandler<ObterPropostaPorIdQuery, Proposta?>
{
    private readonly IPropostaRepository _repo;
    public ObterPropostaPorIdQueryHandler(IPropostaRepository repo) => _repo = repo;
    public Task<Proposta?> Handle(ObterPropostaPorIdQuery request, CancellationToken cancellationToken)
        => _repo.GetByIdAsync(request.Id, cancellationToken);
}

public sealed class ListarPropostasQueryHandler : IRequestHandler<ListarPropostasQuery, (IReadOnlyList<Proposta> Items, int TotalCount)>
{
    private readonly IPropostaRepository _repo;
    public ListarPropostasQueryHandler(IPropostaRepository repo) => _repo = repo;
    public Task<(IReadOnlyList<Proposta> Items, int TotalCount)> Handle(ListarPropostasQuery request, CancellationToken cancellationToken)
        => _repo.ListAsync(request.Page, request.PageSize, request.DataInicial, request.DataFinal, cancellationToken);
}
