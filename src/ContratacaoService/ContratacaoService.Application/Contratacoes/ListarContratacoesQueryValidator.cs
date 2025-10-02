using FluentValidation;

namespace ContratacaoService.Application.Contratacoes;

public sealed class ListarContratacoesQueryValidator : AbstractValidator<ListarContratacoesQuery>
{
    public ListarContratacoesQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Número da página deve ser maior que zero");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(100)
            .WithMessage("Tamanho da página deve ser entre 1 e 100");

        // DataInicial <= DataFinal quando ambos informados
        When(x => x.DataInicial.HasValue && x.DataFinal.HasValue, () =>
        {
            RuleFor(x => x)
                .Must(x => x.DataInicial!.Value <= x.DataFinal!.Value)
                .WithMessage("Data inicial deve ser menor ou igual à data final");
        });
    }
}