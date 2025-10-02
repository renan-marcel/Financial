using MediatR;
using PropostaService.Application.Abstractions;
using PropostaService.Domain;
using SharedKernel.Abstractions.Clock;
using SharedKernel.Abstractions.Identity;

namespace PropostaService.Application.Propostas.Commands;

public sealed class CriarPropostaCommandHandler : IRequestHandler<CriarPropostaCommand, Guid>
{
    private readonly IPropostaRepository _repo;
    private readonly IDateTimeProvider _clock;
    private readonly ICurrentUser _currentUser;

    public CriarPropostaCommandHandler(IPropostaRepository repo, IDateTimeProvider clock, ICurrentUser currentUser)
    {
        _repo = repo;
        _clock = clock;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(CriarPropostaCommand request, CancellationToken cancellationToken)
    {
        var proposta = new Proposta(Guid.NewGuid(), request.NomeCliente, request.DocumentoCliente, request.ValorSeguro, _clock.UtcNow)
        {
            UserId = _currentUser.IsAuthenticated ? _currentUser.UserId : Guid.Empty
        };
        await _repo.AddAsync(proposta, cancellationToken);
        await _repo.SaveChangesAsync(cancellationToken);
        return proposta.Id;
    }
}
