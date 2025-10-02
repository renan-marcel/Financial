using SharedKernel.Exceptions;

namespace SharedKernel.ValueObjects;

/// <summary>
/// Representa um valor monetário no sistema, garantindo que seja sempre um valor positivo.
/// </summary>
public readonly record struct ValorMonetario
{
    public decimal Valor { get; }

    private ValorMonetario(decimal valor)
    {
        Valor = valor;
    }

    /// <summary>
    /// Factory method para criar uma instância de ValorMonetario.
    /// Garante que a regra de negócio (valor > 0) seja atendida.
    /// </summary>
    public static ValorMonetario Criar(decimal valor)
    {
        if (valor <= 0)
        {
            throw new ValorInvalidoException("O valor do lançamento deve ser positivo.");
        }
        return new ValorMonetario(valor);
    }

    // Sobrecarga de operadores para facilitar o uso
    public static implicit operator decimal(ValorMonetario valor) => valor.Valor;
    public static explicit operator ValorMonetario(decimal valor) => Criar(valor);
}