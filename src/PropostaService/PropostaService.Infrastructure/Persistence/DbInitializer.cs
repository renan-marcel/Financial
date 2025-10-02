using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


namespace PropostaService.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var sp = scope.ServiceProvider;
        var environment = sp.GetRequiredService<IHostEnvironment>();

        if (environment.IsProduction()) return;

        var propostaDbContextFactory = sp.GetRequiredService<IDbContextFactory<PropostaDbContext>>();
        await using var propostaDbContext = await propostaDbContextFactory.CreateDbContextAsync();
        if ((await propostaDbContext.Database.GetPendingMigrationsAsync()).Any())
        {
            await propostaDbContext.Database.MigrateAsync();
        }
    }
}