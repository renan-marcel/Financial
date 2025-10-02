using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SharedKernel.ValueObjects;

namespace PropostaService.Infrastructure.Persistence.Converters;

/// <summary>
/// Conversor para mapear ValorMonetario para decimal no banco de dados
/// </summary>
public class ValorMonetarioConverter : ValueConverter<ValorMonetario, decimal>
{
    public ValorMonetarioConverter() : base(
        valorMonetario => valorMonetario.Valor,
        valor => ValorMonetario.Criar(valor))
    {
    }
}