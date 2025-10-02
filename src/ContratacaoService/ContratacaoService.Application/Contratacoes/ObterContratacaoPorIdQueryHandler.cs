using ContratacaoService.Application.Abstractions;
using MediatR;

namespace ContratacaoService.Application.Contratacoes;

public sealed class ObterContratacaoPorIdQueryHandler : IRequestHandler<ObterContratacaoPorIdQuery, ContratacaoDto?>
{
    private readonly IContratacaoRepository _repository;

    public ObterContratacaoPorIdQueryHandler(IContratacaoRepository repository)
    {
        _repository = repository;
    }

    public async Task<ContratacaoDto?> Handle(ObterContratacaoPorIdQuery request, CancellationToken cancellationToken)
    {
        var contratacao = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (contratacao is null)
            return null;

        return new ContratacaoDto(contratacao.Id, contratacao.PropostaId, contratacao.DataCriacao);
    }
}