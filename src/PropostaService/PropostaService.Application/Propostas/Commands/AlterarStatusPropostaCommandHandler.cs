using MediatR;
using PropostaService.Application.Abstractions;
using PropostaService.Domain;
using SharedKernel.Messaging.Events;

namespace PropostaService.Application.Propostas.Commands;

public sealed class AlterarStatusPropostaCommandHandler : IRequestHandler<AlterarStatusPropostaCommand>
{
    private readonly IPropostaRepository _repo;
    private readonly IEventPublisher _publisher;

    public AlterarStatusPropostaCommandHandler(IPropostaRepository repo, IEventPublisher publisher)
    {
        _repo = repo;
        _publisher = publisher;
    }

    public async Task Handle(AlterarStatusPropostaCommand request, CancellationToken cancellationToken)
    {
        var proposta = await _repo.GetByIdAsync(request.Id, cancellationToken) ?? throw new KeyNotFoundException("Proposta não encontrada");
        var statusAnterior = proposta.Status;
        proposta.AlterarStatus(request.NovoStatus);
        await _repo.UpdateAsync(proposta, cancellationToken);
        await _repo.SaveChangesAsync(cancellationToken);

        if (statusAnterior != PropostaStatus.Aprovada && proposta.Status == PropostaStatus.Aprovada)
        {
            var evt = new PropostaAprovadaEvent
            {
                PropostaId = proposta.Id,
                NomeCliente = proposta.NomeCliente,
                DocumentoCliente = proposta.DocumentoCliente,
                ValorSeguro = proposta.ValorSeguro
            };
            await _publisher.PublishAsync(evt, routingKey: "contratacao-proposta-aprovada", cancellationToken);
        }
    }
}
