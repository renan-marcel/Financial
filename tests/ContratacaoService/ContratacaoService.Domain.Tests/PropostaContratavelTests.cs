using Shouldly;

namespace ContratacaoService.Domain.Tests;

public class PropostaContratavelTests
{
    [Fact]
    public void Construtor_Valido_DeveCriarComPropostaIdInformado()
    {
        var propostaId = Guid.NewGuid();

        var pc = new PropostaContratavel(propostaId);

        pc.Id.ShouldNotBe(Guid.Empty);
        pc.PropostaId.ShouldBe(propostaId);
    }

    [Fact]
    public void Construtor_ComPropostaIdVazio_DeveLancarArgumentException()
    {
        Should.Throw<ArgumentException>(() => _ = new PropostaContratavel(Guid.Empty));
    }
}
