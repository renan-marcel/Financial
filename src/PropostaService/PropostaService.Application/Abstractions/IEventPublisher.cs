namespace PropostaService.Application.Abstractions;

public interface IEventPublisher
{
    Task PublishAsync<T>(T @event, string routingKey, CancellationToken ct = default);
}
