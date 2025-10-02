using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


namespace ContratacaoService.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var sp = scope.ServiceProvider;
        var environment = sp.GetRequiredService<IHostEnvironment>();

        if (environment.IsProduction()) return;

        var contratacaoDbContextFactory = sp.GetRequiredService<IDbContextFactory<ContratacaoDbContext>>();
        await using var contratacaoDbContext = await contratacaoDbContextFactory.CreateDbContextAsync();
        if ((await contratacaoDbContext.Database.GetPendingMigrationsAsync()).Any())
        {
            await contratacaoDbContext.Database.MigrateAsync();
        }
    }
}