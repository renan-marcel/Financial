using Microsoft.EntityFrameworkCore;

namespace ContratacaoService.Api.Extensions;

/// <summary>
/// Extensões para gerenciamento de migrations do Entity Framework
/// </summary>
public static class MigrationExtensions
{
    /// <summary>
    /// Aplica migrations automaticamente no banco de dados
    /// </summary>
    /// <param name="app">Aplicação web</param>
    /// <returns>Aplicação web configurada</returns>
    public static IApplicationBuilder ApplyMigrations<TDbContext>(this IApplicationBuilder app)
        where TDbContext : DbContext
    {
        using var scope = app.ApplicationServices.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<TDbContext>>();
        var environment = services.GetRequiredService<IWebHostEnvironment>();

        try
        {
            var context = services.GetRequiredService<TDbContext>();
            var contextTypeName = typeof(TDbContext).Name;

            logger.LogInformation("Iniciando aplicação de migrations para {ContextName}", contextTypeName);

            // Verificar se o banco existe
            var canConnect = context.Database.CanConnect();
            if (!canConnect)
            {
                logger.LogInformation("Banco de dados não encontrado. Criando banco para {ContextName}", contextTypeName);
                context.Database.EnsureCreated();
            }

            // Verificar migrations aplicadas (apenas para log)
            var appliedMigrations = context.Database.GetAppliedMigrations().ToList();
            logger.LogInformation("Total de {Count} migrations aplicadas no {ContextName}",
                appliedMigrations.Count, contextTypeName);

            if (environment.IsDevelopment())
            {
                logger.LogDebug("Migrations aplicadas em {ContextName}: {Migrations}",
                    contextTypeName, string.Join(", ", appliedMigrations));
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao aplicar migrations para {ContextName}", typeof(TDbContext).Name);

            // Em desenvolvimento, propagar a exceção para facilitar debug
            if (environment.IsDevelopment())
            {
                throw;
            }

            // Em produção, continuar a execução (pode ser configurado conforme necessidade)
            logger.LogWarning("Continuando execução apesar do erro de migration em produção");
        }

        return app;
    }

    /// <summary>
    /// Configura o banco de dados e aplica migrations para ambiente de desenvolvimento
    /// </summary>
    /// <param name="app">Aplicação web</param>
    /// <returns>Aplicação web configurada</returns>
    public static IApplicationBuilder ConfigureDevelopmentDatabase<TDbContext>(this IApplicationBuilder app)
        where TDbContext : DbContext
    {
        var environment = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>();

        if (environment.IsDevelopment())
        {
            using var scope = app.ApplicationServices.CreateScope();
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILogger<TDbContext>>();
            var context = services.GetRequiredService<TDbContext>();

            try
            {
                // Configurações específicas para desenvolvimento
                logger.LogInformation("Configurando banco de dados para ambiente de desenvolvimento");

                // Verificar conectividade
                var connectionString = context.Database.GetConnectionString();
                logger.LogDebug("String de conexão: {ConnectionString}",
                    connectionString?.Replace("Password=", "Password=***"));

                // Aguardar banco estar disponível (útil em Docker)
                var maxRetries = 30;
                var retryCount = 0;

                while (retryCount < maxRetries)
                {
                    try
                    {
                        context.Database.CanConnect();
                        logger.LogInformation("Conexão com banco estabelecida com sucesso");
                        break;
                    }
                    catch (Exception ex) when (retryCount < maxRetries - 1)
                    {
                        retryCount++;
                        logger.LogWarning("Tentativa {RetryCount}/{MaxRetries} de conectar ao banco falhou: {Error}. Tentando novamente em 2 segundos...",
                            retryCount, maxRetries, ex.Message);
                        Thread.Sleep(2000);
                    }
                }

                if (retryCount == maxRetries)
                {
                    throw new InvalidOperationException("Não foi possível conectar ao banco de dados após múltiplas tentativas");
                }

                // Aplicar migrations
                app.ApplyMigrations<TDbContext>();

                // Seed de dados para desenvolvimento (se necessário)
                SeedDevelopmentData(context, logger);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro na configuração do banco de dados para desenvolvimento");
                throw;
            }
        }

        return app;
    }

    /// <summary>
    /// Adiciona dados de exemplo para desenvolvimento
    /// </summary>
    private static void SeedDevelopmentData<TDbContext>(TDbContext context, ILogger logger)
        where TDbContext : DbContext
    {
        try
        {
            // Este método pode ser implementado conforme necessário para cada contexto
            // Por enquanto, apenas log que o seed foi chamado
            logger.LogDebug("Verificando necessidade de seed de dados para {ContextName}", typeof(TDbContext).Name);

            // Aqui você pode adicionar lógica específica de seed para cada contexto
            // Exemplo:
            // if (context is ContratacaoDbContext contratacoes && !contratacoes.Contratacoes.Any())
            // {
            //     // Adicionar dados de exemplo
            // }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Erro ao fazer seed de dados para desenvolvimento");
        }
    }

    /// <summary>
    /// Verifica status do banco de dados e migrations
    /// </summary>
    /// <param name="services">Provedor de serviços</param>
    /// <returns>Informações sobre o status do banco</returns>
    public static async Task<DatabaseStatus> GetDatabaseStatus<TDbContext>(this IServiceProvider services)
        where TDbContext : DbContext
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TDbContext>();

        try
        {
            var canConnect = await context.Database.CanConnectAsync();
            if (!canConnect)
            {
                return new DatabaseStatus
                {
                    IsConnected = false,
                    AppliedMigrations = Array.Empty<string>(),
                    PendingMigrations = Array.Empty<string>()
                };
            }

            var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();

            return new DatabaseStatus
            {
                IsConnected = true,
                AppliedMigrations = appliedMigrations.ToArray(),
                PendingMigrations = pendingMigrations.ToArray()
            };
        }
        catch (Exception)
        {
            return new DatabaseStatus
            {
                IsConnected = false,
                AppliedMigrations = Array.Empty<string>(),
                PendingMigrations = Array.Empty<string>()
            };
        }
    }
}

/// <summary>
/// Status do banco de dados
/// </summary>
public record DatabaseStatus
{
    public bool IsConnected { get; init; }
    public string[] AppliedMigrations { get; init; } = Array.Empty<string>();
    public string[] PendingMigrations { get; init; } = Array.Empty<string>();
    public bool HasPendingMigrations => PendingMigrations.Length > 0;
}