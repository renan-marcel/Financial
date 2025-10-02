using ContratacaoService.Application.Abstractions;
using MediatR;

namespace ContratacaoService.Application.Contratacoes;

public sealed class ListarPropostasDisponiveisQueryHandler : IRequestHandler<ListarPropostasDisponiveisQuery, ListarPropostasDisponiveisResult>
{
    private readonly IPropostaContratavelRepository _repository;

    public ListarPropostasDisponiveisQueryHandler(IPropostaContratavelRepository repository)
    {
        _repository = repository;
    }

    public async Task<ListarPropostasDisponiveisResult> Handle(ListarPropostasDisponiveisQuery request, CancellationToken cancellationToken)
    {
        var propostas = await _repository.GetAvailableForContractAsync(cancellationToken);

        var propostasDto = propostas.Select(x => new PropostaContratavelDto(x.Id, x.PropostaId));

        return new ListarPropostasDisponiveisResult(propostasDto);
    }
}