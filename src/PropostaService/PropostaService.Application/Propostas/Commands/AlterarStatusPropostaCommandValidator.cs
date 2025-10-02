using FluentValidation;
using PropostaService.Domain;

namespace PropostaService.Application.Propostas.Commands;

public sealed class AlterarStatusPropostaCommandValidator : AbstractValidator<AlterarStatusPropostaCommand>
{
    public AlterarStatusPropostaCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.NovoStatus).IsInEnum().NotEqual(PropostaStatus.EmAnalise);
    }
}
