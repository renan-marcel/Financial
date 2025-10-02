using ContratacaoService.Application.Contratacoes;
using Shouldly;

namespace ContratacaoService.Application.Tests.Validators;

public class ContratarPropostaCommandValidatorTests
{
    [Fact]
    public void PropostaId_Vazio_Deve_Falhar()
    {
        var validator = new ContratarPropostaCommandValidator();
        var result = validator.Validate(new ContratarPropostaCommand(Guid.Empty));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(ContratarPropostaCommand.PropostaId));
    }

    [Fact]
    public void PropostaId_Valido_Deve_Passar()
    {
        var validator = new ContratarPropostaCommandValidator();
        var result = validator.Validate(new ContratarPropostaCommand(Guid.NewGuid()));

        result.IsValid.ShouldBeTrue();
    }
}
