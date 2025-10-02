using SharedKernel.Messaging.Events;
using Shouldly;

namespace SharedKernel.Tests.Messaging.Events;

public class PropostaAprovadaEventTests
{
    [Fact]
    public void Default_AprovadaEm_ShouldBe_UtcNow_Close()
    {
        var before = DateTimeOffset.UtcNow;

        var evt = new PropostaAprovadaEvent
        {
            PropostaId = Guid.NewGuid(),
            NomeCliente = "Cliente Teste",
            DocumentoCliente = "12345678900",
            ValorSeguro = 1000m
        };

        var after = DateTimeOffset.UtcNow;

        evt.AprovadaEm.ShouldBeGreaterThanOrEqualTo(before);
        evt.AprovadaEm.ShouldBeLessThanOrEqualTo(after);
    }
}
