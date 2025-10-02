using Bogus;
using Microsoft.EntityFrameworkCore;
using PropostaService.Domain;
using PropostaService.Infrastructure.Persistence;
using PropostaService.Infrastructure.Repositories;
using SharedKernel.ValueObjects;
using Shouldly;

namespace PropostaService.Infrastructure.Tests.Persistence;

public class PropostaRepositoryTests
{
    private static PropostaDbContext CreateInMemory()
    {
        var options = new DbContextOptionsBuilder<PropostaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new PropostaDbContext(options);
    }

    private static Proposta Nova(string nome = "Fulano")
        => new Proposta(Guid.NewGuid(), nome, "123", ValorMonetario.Criar(100), DateTimeOffset.UtcNow);

    [Fact]
    public async Task Add_GetById_SaveChanges()
    {
        await using var ctx = CreateInMemory();
        var repo = new PropostaRepository(ctx);
        var p = Nova(new Faker("pt_BR").Person.FullName);

        await repo.AddAsync(p);
        await repo.SaveChangesAsync();

        var found = await repo.GetByIdAsync(p.Id);
        found.ShouldNotBeNull();
        found!.Id.ShouldBe(p.Id);
    }

    [Fact]
    public async Task ListAsync_Paginacao()
    {
        await using var ctx = CreateInMemory();
        var repo = new PropostaRepository(ctx);

        for (int i = 0; i < 25; i++)
            await repo.AddAsync(Nova($"Cliente {i:00}"));
        await repo.SaveChangesAsync();

        var (items, total) = await repo.ListAsync(2, 10, null, null, CancellationToken.None);

        total.ShouldBe(25);
        items.Count.ShouldBe(10);
    }
}
