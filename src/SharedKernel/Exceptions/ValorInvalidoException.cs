namespace SharedKernel.Exceptions;

/// <summary>
/// Exceção lançada quando um valor monetário inválido é tentado criar.
/// </summary>
public class ValorInvalidoException : Exception
{
    public ValorInvalidoException(string message) : base(message)
    {
    }
}