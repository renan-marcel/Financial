using ContratacaoService.Api.Extensions;
using ContratacaoService.Application.Extensions;
using ContratacaoService.Infrastructure.Extensions;
using Serilog;
using SharedKernel.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Serilog (bootstrap)
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

builder.Host.UseSerilog((context, services, loggerConfiguration) =>
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
);

// Adicionar serviços por camada
builder.Services.AddShared();
builder.Services.AddApiServices();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

// Configurar pipeline da aplicação
app.UseApiServices();

Log.Information("ContratacaoService iniciado com sucesso");

await app.RunAsync();
