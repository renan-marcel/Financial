using FluentValidation;
using PropostaService.Application.Behaviors;
using PropostaService.Application.Propostas.Commands;
using SharedKernel.ValueObjects;
using Shouldly;

namespace PropostaService.Application.Tests.Behaviors;

public class ValidationBehaviorTests
{
    [Fact]
    public async Task Deve_Lancar_ValidationException_Quando_RegrasForemVioladas()
    {
        var validator = new InlineValidator<CriarPropostaCommand>();
        validator.RuleFor(x => x.NomeCliente).NotEmpty();
        validator.RuleFor(x => x.DocumentoCliente).NotEmpty();
        validator.RuleFor(x => x.ValorSeguro.Valor).GreaterThan(0);

        var behavior = new ValidationBehavior<CriarPropostaCommand, Guid>(new[] { validator });

        var invalid = new CriarPropostaCommand("", "", default);

        await Should.ThrowAsync<ValidationException>(async () =>
        {
            await behavior.Handle(invalid, _ => Task.FromResult(Guid.NewGuid()), CancellationToken.None);
        });
    }

    [Fact]
    public async Task Deve_Prosseguir_Quando_SemFalhas()
    {
        var validator = new InlineValidator<CriarPropostaCommand>();
        validator.RuleFor(x => x.NomeCliente).NotEmpty();
        validator.RuleFor(x => x.DocumentoCliente).NotEmpty();
        validator.RuleFor(x => x.ValorSeguro.Valor).GreaterThan(0);

        var behavior = new ValidationBehavior<CriarPropostaCommand, Guid>(new[] { validator });

        var valid = new CriarPropostaCommand("Fulano", "123", ValorMonetario.Criar(10));

        var result = await behavior.Handle(valid, _ => Task.FromResult(Guid.NewGuid()), CancellationToken.None);

        result.ShouldNotBe(Guid.Empty);
    }
}
