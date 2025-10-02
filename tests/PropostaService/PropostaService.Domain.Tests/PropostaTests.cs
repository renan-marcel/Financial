using Bogus;
using SharedKernel.ValueObjects;
using Shouldly;

namespace PropostaService.Domain.Tests;

public class PropostaTests
{
    private static (Guid id, string nome, string documento, ValorMonetario valor, DateTimeOffset criadoEm) NovaEntradaValida()
    {
        var faker = new Faker("pt_BR");
        var nome = faker.Person.FullName;
        var documento = faker.Random.ReplaceNumbers("##############");
        return (Guid.NewGuid(), nome, documento, ValorMonetario.Criar(1000m), DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Construtor_Valido_DeveInicializarCorretamente()
    {
        var (id, nome, documento, valor, criadoEm) = NovaEntradaValida();

        var proposta = new Proposta(id, nome, documento, valor, criadoEm);

        proposta.Id.ShouldBe(id);
        proposta.NomeCliente.ShouldBe(nome);
        proposta.DocumentoCliente.ShouldBe(documento);
        ((decimal)proposta.ValorSeguro).ShouldBe((decimal)valor);
        proposta.Status.ShouldBe(PropostaStatus.EmAnalise);
        proposta.DataCriacao.ShouldBe(criadoEm);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Construtor_ComNomeInvalido_DeveLancarArgumentException(string? nomeInvalido)
    {
        var entrada = NovaEntradaValida();
        Should.Throw<ArgumentException>(() => _ = new Proposta(entrada.id, nomeInvalido!, entrada.documento, entrada.valor, entrada.criadoEm));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Construtor_ComDocumentoInvalido_DeveLancarArgumentException(string? documentoInvalido)
    {
        var entrada = NovaEntradaValida();
        Should.Throw<ArgumentException>(() => _ = new Proposta(entrada.id, entrada.nome, documentoInvalido!, entrada.valor, entrada.criadoEm));
    }

    [Fact]
    public void Construtor_ComValorSeguroDefault_DeveLancarArgumentOutOfRangeException()
    {
        var entrada = NovaEntradaValida();
        var valorDefault = default(ValorMonetario); // 0
        Should.Throw<ArgumentOutOfRangeException>(() => _ = new Proposta(entrada.id, entrada.nome, entrada.documento, valorDefault, entrada.criadoEm));
    }

    [Fact]
    public void Aprovar_DeveAlterarStatus_De_EmAnalise_Para_Aprovada()
    {
        var (id, nome, doc, valor, criadoEm) = NovaEntradaValida();
        var proposta = new Proposta(id, nome, doc, valor, criadoEm);

        proposta.Status.ShouldBe(PropostaStatus.EmAnalise);

        proposta.Aprovar();

        proposta.Status.ShouldBe(PropostaStatus.Aprovada);
    }

    [Fact]
    public void Aprovar_QuandoJaAprovada_DeveLancarInvalidOperationException()
    {
        var (id, nome, doc, valor, criadoEm) = NovaEntradaValida();
        var p = new Proposta(id, nome, doc, valor, criadoEm);
        p.Aprovar();

        Should.Throw<InvalidOperationException>(() => p.Aprovar());
    }

    [Fact]
    public void Aprovar_QuandoRejeitada_DeveLancarInvalidOperationException()
    {
        var (id, nome, doc, valor, criadoEm) = NovaEntradaValida();
        var p = new Proposta(id, nome, doc, valor, criadoEm);
        p.Rejeitar();

        Should.Throw<InvalidOperationException>(() => p.Aprovar());
    }

    [Fact]
    public void Rejeitar_DeveAlterarStatus_De_EmAnalise_Para_Rejeitada()
    {
        var (id, nome, doc, valor, criadoEm) = NovaEntradaValida();
        var p = new Proposta(id, nome, doc, valor, criadoEm);

        p.Rejeitar();

        p.Status.ShouldBe(PropostaStatus.Rejeitada);
    }

    [Fact]
    public void Rejeitar_QuandoJaRejeitada_DeveLancarInvalidOperationException()
    {
        var (id, nome, doc, valor, criadoEm) = NovaEntradaValida();
        var p = new Proposta(id, nome, doc, valor, criadoEm);
        p.Rejeitar();

        Should.Throw<InvalidOperationException>(() => p.Rejeitar());
    }

    [Fact]
    public void Rejeitar_QuandoAprovada_DeveLancarInvalidOperationException()
    {
        var (id, nome, doc, valor, criadoEm) = NovaEntradaValida();
        var p = new Proposta(id, nome, doc, valor, criadoEm);
        p.Aprovar();

        Should.Throw<InvalidOperationException>(() => p.Rejeitar());
    }

    [Fact]
    public void AlterarStatus_Aprovada_DeveAprovar()
    {
        var (id, nome, doc, valor, criadoEm) = NovaEntradaValida();
        var p = new Proposta(id, nome, doc, valor, criadoEm);

        p.AlterarStatus(PropostaStatus.Aprovada);

        p.Status.ShouldBe(PropostaStatus.Aprovada);
    }

    [Fact]
    public void AlterarStatus_Rejeitada_DeveRejeitar()
    {
        var (id, nome, doc, valor, criadoEm) = NovaEntradaValida();
        var p = new Proposta(id, nome, doc, valor, criadoEm);

        p.AlterarStatus(PropostaStatus.Rejeitada);

        p.Status.ShouldBe(PropostaStatus.Rejeitada);
    }

    [Fact]
    public void AlterarStatus_ParaMesmoStatus_NaoDeveLancar()
    {
        var (id, nome, doc, valor, criadoEm) = NovaEntradaValida();
        var p = new Proposta(id, nome, doc, valor, criadoEm);
        p.Aprovar();

        var ex = Record.Exception(() => p.AlterarStatus(PropostaStatus.Aprovada));

        ex.ShouldBeNull();
        p.Status.ShouldBe(PropostaStatus.Aprovada);
    }

    [Fact]
    public void AlterarStatus_ParaEmAnalise_DeveLancarInvalidOperationException()
    {
        var (id, nome, doc, valor, criadoEm) = NovaEntradaValida();
        var p = new Proposta(id, nome, doc, valor, criadoEm);
        p.Aprovar();

        Should.Throw<InvalidOperationException>(() => p.AlterarStatus(PropostaStatus.EmAnalise));
    }
}
