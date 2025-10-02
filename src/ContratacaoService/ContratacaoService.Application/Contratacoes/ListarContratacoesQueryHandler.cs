using ContratacaoService.Application.Abstractions;
using MediatR;

namespace ContratacaoService.Application.Contratacoes;

public sealed class ListarContratacoesQueryHandler : IRequestHandler<ListarContratacoesQuery, ListarContratacoesResult>
{
    private readonly IContratacaoRepository _repository;

    public ListarContratacoesQueryHandler(IContratacaoRepository repository)
    {
        _repository = repository;
    }

    public async Task<ListarContratacoesResult> Handle(ListarContratacoesQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await _repository.GetPagedAsync(request.Page, request.PageSize, request.DataInicial, request.DataFinal, cancellationToken);

        var itemsDto = items.Select(x => new ContratacaoDto(x.Id, x.PropostaId, x.DataCriacao));

        return new ListarContratacoesResult(total, itemsDto);
    }
}