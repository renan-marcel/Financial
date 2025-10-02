using ContratacaoService.Application.Contratacoes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ContratacaoService.Api.Endpoints;

public static class ContratacoesEndpoints
{
    public static IEndpointRouteBuilder MapContratacoesEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/contratacoes").WithTags("Contratações").RequireAuthorization();

        // POST /api/contratacoes
        group.MapPost("/", async ([FromServices] IMediator mediator, [FromBody] ContratarPropostaCommand command) =>
        {
            var id = await mediator.Send(command);
            return Results.Ok(new { id });
        })
        .WithName("ContratarProposta")
        .WithOpenApi();

        // GET /api/contratacoes
        group.MapGet("/", async ([FromServices] IMediator mediator, [FromQuery] int page, [FromQuery] int pageSize, [FromQuery] DateTimeOffset? dataInicial, [FromQuery] DateTimeOffset? dataFinal) =>
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 20;
            var result = await mediator.Send(new ListarContratacoesQuery(page, pageSize, dataInicial, dataFinal));
            return Results.Ok(result);
        })
        .WithName("ListarContratacoes")
        .WithOpenApi();

        // GET /api/contratacoes/{id}
        group.MapGet("/{id:guid}", async ([FromServices] IMediator mediator, Guid id) =>
        {
            var result = await mediator.Send(new ObterContratacaoPorIdQuery(id));
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("ObterContratacaoPorId")
        .WithOpenApi();

        // GET /api/contratacoes/propostas-disponiveis
        group.MapGet("/propostas-disponiveis", async ([FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(new ListarPropostasDisponiveisQuery());
            return Results.Ok(result);
        })
        .WithName("ListarPropostasDisponiveis")
        .WithOpenApi();

        return endpoints;
    }
}
