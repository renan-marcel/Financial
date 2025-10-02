using FluentValidation;

namespace ContratacaoService.Application.Contratacoes;

public sealed class ContratarPropostaCommandValidator : AbstractValidator<ContratarPropostaCommand>
{
    public ContratarPropostaCommandValidator()
    {
        RuleFor(x => x.PropostaId).NotEmpty();
    }
}
