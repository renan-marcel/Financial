using MassTransit;
using Microsoft.Extensions.Logging;
using PropostaService.Application.Abstractions;

namespace PropostaService.Infrastructure.Messaging;

public sealed class MassTransitEventPublisher : IEventPublisher
{
    private readonly ISendEndpointProvider _sendEndpointProvider;
    private readonly ILogger<MassTransitEventPublisher> _logger;

    public MassTransitEventPublisher(ISendEndpointProvider sendEndpointProvider, ILogger<MassTransitEventPublisher> logger)
    {
        _sendEndpointProvider = sendEndpointProvider;
        _logger = logger;
    }

    public async Task PublishAsync<T>(T @event, string routingKey, CancellationToken ct = default)
    {
        try
        {
            // Configurar o endpoint específico baseado no routing key
            var queueName = routingKey;
            var endpoint = await _sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{queueName}"));

            await endpoint.Send(@event, ct);
            _logger.LogInformation("Evento enviado diretamente para fila {QueueName}: {EventType} RoutingKey={RoutingKey}",
                queueName, typeof(T).Name, routingKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao enviar evento via MassTransit: {EventType} RoutingKey={RoutingKey}",
                typeof(T).Name, routingKey);
            throw;
        }
    }
}