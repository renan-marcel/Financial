using ContratacaoService.Application.Contratacoes;
using Shouldly;

namespace ContratacaoService.Application.Tests.Validators;

public class QueryValidatorsTests
{
    [Fact]
    public void ObterContratacaoPorId_IdVazio_DeveFalhar()
    {
        var validator = new ObterContratacaoPorIdQueryValidator();
        var result = validator.Validate(new ObterContratacaoPorIdQuery(Guid.Empty));
        result.IsValid.ShouldBeFalse();
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public void ListarContratacoes_ParametrosInvalidos_DeveFalhar(int page, int pageSize)
    {
        var validator = new ListarContratacoesQueryValidator();
        var result = validator.Validate(new ListarContratacoesQuery(page, pageSize));
        result.IsValid.ShouldBeFalse();
    }

    [Fact]
    public void ListarContratacoes_ParametrosValidos_DevePassar()
    {
        var validator = new ListarContratacoesQueryValidator();
        var result = validator.Validate(new ListarContratacoesQuery(1, 50));
        result.IsValid.ShouldBeTrue();
    }
}
