using PropostaService.Application.Propostas.Commands;
using PropostaService.Domain;
using Shouldly;

namespace PropostaService.Application.Tests.Validators;

public class AlterarStatusPropostaCommandValidatorTests
{
    private static AlterarStatusPropostaCommandValidator CreateValidator() => new();

    [Fact]
    public void Deve_Ser_Valido_Quando_DadosCorretos()
    {
        var cmd = new AlterarStatusPropostaCommand(Guid.NewGuid(), PropostaStatus.Aprovada);

        var validator = CreateValidator();
        var result = validator.Validate(cmd);

        result.IsValid.ShouldBeTrue();
        result.Errors.ShouldBeEmpty();
    }

    [Fact]
    public void Id_Vazio_Deve_Falhar()
    {
        var cmd = new AlterarStatusPropostaCommand(Guid.Empty, PropostaStatus.Aprovada);

        var validator = CreateValidator();
        var result = validator.Validate(cmd);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(AlterarStatusPropostaCommand.Id));
    }

    [Fact]
    public void Status_EmAnalise_Deve_Falhar()
    {
        var cmd = new AlterarStatusPropostaCommand(Guid.NewGuid(), PropostaStatus.EmAnalise);

        var validator = CreateValidator();
        var result = validator.Validate(cmd);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(AlterarStatusPropostaCommand.NovoStatus));
    }
}
