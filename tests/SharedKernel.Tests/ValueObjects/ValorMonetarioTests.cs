using SharedKernel.Exceptions;
using SharedKernel.ValueObjects;
using Shouldly;

namespace SharedKernel.Tests.ValueObjects;

public class ValorMonetarioTests
{
    [Theory]
    [InlineData(0.01)]
    [InlineData(1)]
    [InlineData(12345.67)]
    public void Criar_DeveRetornarInstanciaValida_ParaValoresPositivos(decimal valor)
    {
        var vm = ValorMonetario.Criar(valor);

        ((decimal)vm).ShouldBe(valor);
        vm.Valor.ShouldBe(valor);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-0.01)]
    [InlineData(-10)]
    public void Criar_DeveLancarExcecao_ParaValoresNaoPositivos(decimal valor)
    {
        var ex = Should.Throw<ValorInvalidoException>(() => ValorMonetario.Criar(valor));
        ex.Message.ShouldContain("positivo");
    }

    [Fact]
    public void Conversoes_DeveFuncionarCorretamente()
    {
        decimal valor = 42.5m;

        var vm = (ValorMonetario)valor; // explicit -> calls Criar
        vm.Valor.ShouldBe(valor);

        decimal convertido = vm; // implicit to decimal
        convertido.ShouldBe(valor);
    }

    [Fact]
    public void Equality_DeveConsiderarMesmoValorComoDiferente()
    {
        // ValorMonetario é record struct com equality por state (Valor)
        var a = ValorMonetario.Criar(10);
        var b = ValorMonetario.Criar(10);

        a.ShouldBe(b);
    }
}
