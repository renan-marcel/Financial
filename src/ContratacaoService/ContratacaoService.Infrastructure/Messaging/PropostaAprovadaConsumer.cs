using ContratacaoService.Domain;
using ContratacaoService.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SharedKernel.Messaging.Events;

namespace ContratacaoService.Infrastructure.Messaging;

public sealed class PropostaAprovadaConsumer : IConsumer<PropostaAprovadaEvent>
{
    private readonly ILogger<PropostaAprovadaConsumer> _logger;
    private readonly ContratacaoDbContext _context;

    public PropostaAprovadaConsumer(ILogger<PropostaAprovadaConsumer> logger, ContratacaoDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task Consume(ConsumeContext<PropostaAprovadaEvent> context)
    {
        try
        {
            var message = context.Message;
            _logger.LogInformation("Processando evento PropostaAprovada: {PropostaId}", message.PropostaId);

            // Verificar se já existe
            var exists = await _context.PropostasContrataveis
                .AnyAsync(x => x.PropostaId == message.PropostaId, context.CancellationToken);

            if (!exists)
            {
                var propostaContratavel = new PropostaContratavel(message.PropostaId);
                await _context.PropostasContrataveis.AddAsync(propostaContratavel, context.CancellationToken);
                await _context.SaveChangesAsync(context.CancellationToken);

                _logger.LogInformation("Proposta contratável criada: {PropostaId}", message.PropostaId);
            }
            else
            {
                _logger.LogInformation("Proposta contratável já existe: {PropostaId}", message.PropostaId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar evento PropostaAprovada: {PropostaId}",
                context.Message.PropostaId);
            throw; // MassTransit irá tratar o retry automaticamente
        }
    }
}
