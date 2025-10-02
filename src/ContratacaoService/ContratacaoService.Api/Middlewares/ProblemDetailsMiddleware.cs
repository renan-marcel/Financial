using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ContratacaoService.Api.Middlewares;

public sealed class ProblemDetailsMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ProblemDetailsMiddleware> _logger;

    public ProblemDetailsMiddleware(RequestDelegate next, ILogger<ProblemDetailsMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            var pd = new ValidationProblemDetails(ex.Errors.GroupBy(e => e.PropertyName).ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            {
                Title = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest,
                Type = "https://tools.ietf.org/html/rfc7807"
            };
            context.Response.StatusCode = pd.Status ?? StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(pd);
        }
        catch (KeyNotFoundException ex)
        {
            var pd = new ProblemDetails
            {
                Title = "Resource not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound,
                Type = "https://tools.ietf.org/html/rfc7807"
            };
            context.Response.StatusCode = pd.Status ?? StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(pd);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            var pd = new ProblemDetails
            {
                Title = "An error occurred while processing your request.",
                Status = StatusCodes.Status500InternalServerError,
                Type = "https://tools.ietf.org/html/rfc7807"
            };
            context.Response.StatusCode = pd.Status ?? StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(pd);
        }
    }
}
