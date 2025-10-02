using FluentValidation;

namespace PropostaService.Application.Propostas.Commands;

public sealed class CriarPropostaCommandValidator : AbstractValidator<CriarPropostaCommand>
{
    public CriarPropostaCommandValidator()
    {
        RuleFor(x => x.NomeCliente).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DocumentoCliente).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ValorSeguro.Valor).GreaterThan(0);
    }
}
