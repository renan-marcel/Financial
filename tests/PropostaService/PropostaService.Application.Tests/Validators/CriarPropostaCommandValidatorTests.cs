using Bogus;
using PropostaService.Application.Propostas.Commands;
using SharedKernel.ValueObjects;
using Shouldly;

namespace PropostaService.Application.Tests.Validators;

public class CriarPropostaCommandValidatorTests
{
    private static CriarPropostaCommandValidator CreateValidator() => new();

    [Fact]
    public void Deve_Ser_Valido_Quando_DadosCorretos()
    {
        var faker = new Faker("pt_BR");
        var cmd = new CriarPropostaCommand(
            faker.Person.FullName,
            faker.Random.ReplaceNumbers("#########################"),
            ValorMonetario.Criar(100m)
        );

        var validator = CreateValidator();
        var result = validator.Validate(cmd);

        result.IsValid.ShouldBeTrue();
        result.Errors.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void NomeCliente_Vazio_Deve_Falhar(string nome)
    {
        var cmd = new CriarPropostaCommand(nome, "123", default);

        var validator = CreateValidator();
        var result = validator.Validate(cmd);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CriarPropostaCommand.NomeCliente));
    }

    [Fact]
    public void NomeCliente_MaiorQue200_Deve_Falhar()
    {
        var nome = new string('a', 201);
        var cmd = new CriarPropostaCommand(nome, "123", ValorMonetario.Criar(10));

        var validator = CreateValidator();
        var result = validator.Validate(cmd);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CriarPropostaCommand.NomeCliente));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void DocumentoCliente_Vazio_Deve_Falhar(string doc)
    {
        var cmd = new CriarPropostaCommand("Fulano", doc, ValorMonetario.Criar(10));

        var validator = CreateValidator();
        var result = validator.Validate(cmd);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CriarPropostaCommand.DocumentoCliente));
    }

    [Fact]
    public void DocumentoCliente_MaiorQue50_Deve_Falhar()
    {
        var doc = new string('1', 51);
        var cmd = new CriarPropostaCommand("Fulano", doc, ValorMonetario.Criar(10));

        var validator = CreateValidator();
        var result = validator.Validate(cmd);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == nameof(CriarPropostaCommand.DocumentoCliente));
    }

    [Fact]
    public void ValorSeguro_MenorOuIgualZero_Deve_Falhar()
    {
        var cmd = new CriarPropostaCommand("Fulano", "123", default); // Valor = 0

        var validator = CreateValidator();
        var result = validator.Validate(cmd);

        result.IsValid.ShouldBeFalse();
        // PropertyName will be "ValorSeguro.Valor" due to nested rule
        result.Errors.ShouldContain(e => e.PropertyName.EndsWith("Valor"));
    }
}
