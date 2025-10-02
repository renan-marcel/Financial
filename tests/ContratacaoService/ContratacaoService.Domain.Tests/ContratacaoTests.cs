using Bogus;
using Shouldly;

namespace ContratacaoService.Domain.Tests;

public class ContratacaoTests
{
    private static (Guid propostaId, DateTimeOffset dataCriacao) NovaEntradaValida()
    {
        var faker = new Faker();
        return (Guid.NewGuid(), faker.Date.RecentOffset().ToUniversalTime());
    }

    [Fact]
    public void Construtor_Valido_DeveInicializarCorretamente()
    {
        var (propostaId, dataCriacao) = NovaEntradaValida();

        var contratacao = new Contratacao(propostaId, dataCriacao);

        contratacao.Id.ShouldNotBe(Guid.Empty);
        contratacao.PropostaId.ShouldBe(propostaId);
        contratacao.DataCriacao.ShouldBe(dataCriacao);
    }

    [Fact]
    public void Construtor_ComPropostaIdVazio_DeveLancarArgumentException()
    {
        var (_, dataCriacao) = NovaEntradaValida();

        var ex = Should.Throw<ArgumentException>(() => _ = new Contratacao(Guid.Empty, dataCriacao));
        ex.ParamName.ShouldBe("propostaId");
    }

    [Fact]
    public void Equals_ReferenciaMesmaInstancia_DeveSerTrue()
    {
        var (propostaId, dataCriacao) = NovaEntradaValida();
        var a = new Contratacao(propostaId, dataCriacao);
        var same = a;

        a.Equals(same).ShouldBeTrue();
    }

    [Fact]
    public void DiferentesInstancias_ComIdsDiferentes_NaoSaoIguais()
    {
        var (p1, d1) = NovaEntradaValida();
        var (p2, d2) = NovaEntradaValida();

        var a = new Contratacao(p1, d1);
        var b = new Contratacao(p2, d2);

        (a == b).ShouldBeFalse();
        a.Equals(b).ShouldBeFalse();
    }
}
