using FluentValidation;

namespace ContratacaoService.Application.Contratacoes;

public sealed class ObterContratacaoPorIdQueryValidator : AbstractValidator<ObterContratacaoPorIdQuery>
{
    public ObterContratacaoPorIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("ID da contratação é obrigatório");
    }
}