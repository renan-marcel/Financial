using MediatR;
using Microsoft.AspNetCore.Mvc;
using PropostaService.Application.Propostas.Commands;
using PropostaService.Application.Propostas.Queries;
using PropostaService.Domain;

namespace PropostaService.Api.Endpoints;

public static class PropostasEndpoints
{
    public static IEndpointRouteBuilder MapPropostasEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/propostas").WithTags("Propostas").RequireAuthorization();

        // POST /api/propostas
        group.MapPost("/", async ([FromServices] IMediator mediator, [FromBody] CriarPropostaCommand command) =>
        {
            var id = await mediator.Send(command);
            return Results.Created($"/api/propostas/{id}", new { id });
        })
        .WithName("CriarProposta")
        .WithOpenApi();

        // GET /api/propostas
        group.MapGet("/", async ([FromServices] IMediator mediator, [FromQuery] int page, [FromQuery] int pageSize, [FromQuery] DateTimeOffset? dataInicial, [FromQuery] DateTimeOffset? dataFinal) =>
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 20;
            var (items, total) = await mediator.Send(new ListarPropostasQuery(page, pageSize, dataInicial, dataFinal));
            return Results.Ok(new { total, items });
        })
        .WithName("ListarPropostas")
        .WithOpenApi();

        // GET /api/propostas/{id}
        group.MapGet("/{id:guid}", async ([FromServices] IMediator mediator, Guid id) =>
        {
            var proposta = await mediator.Send(new ObterPropostaPorIdQuery(id));
            return proposta is null ? Results.NotFound() : Results.Ok(proposta);
        })
        .WithName("ObterPropostaPorId")
        .WithOpenApi();

        // PUT /api/propostas/{id}/status
        group.MapPut("/{id:guid}/status", async ([FromServices] IMediator mediator, Guid id, [FromBody] AlterarStatusPropostaModel model) =>
        {
            await mediator.Send(new AlterarStatusPropostaCommand(id, model.NovoStatus));
            return Results.NoContent();
        })
        .WithName("AlterarStatusProposta")
        .WithOpenApi();

        return endpoints;
    }

    public record AlterarStatusPropostaModel(PropostaStatus NovoStatus);
}
