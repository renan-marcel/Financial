namespace SharedKernel.Messaging.Events;

public sealed record PropostaAprovadaEvent
{
    public required Guid PropostaId { get; init; }
    public required string NomeCliente { get; init; }
    public required string DocumentoCliente { get; init; }
    public required decimal ValorSeguro { get; init; }
    public DateTimeOffset AprovadaEm { get; init; } = DateTimeOffset.UtcNow;
}
