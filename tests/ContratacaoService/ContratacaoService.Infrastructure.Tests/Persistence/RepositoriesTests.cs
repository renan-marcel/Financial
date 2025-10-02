using ContratacaoService.Domain;
using ContratacaoService.Infrastructure.Persistence;
using ContratacaoService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace ContratacaoService.Infrastructure.Tests.Persistence;

public class RepositoriesTests
{
    private static ContratacaoDbContext CreateInMemory()
    {
        var options = new DbContextOptionsBuilder<ContratacaoDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ContratacaoDbContext(options);
    }

    [Fact]
    public async Task ContratacaoRepository_Add_GetPaged_GetById()
    {
        await using var ctx = CreateInMemory();
        var repo = new ContratacaoRepository(ctx);
        var c1 = new Contratacao(Guid.NewGuid(), DateTimeOffset.UtcNow);

        await repo.AddAsync(c1);
        await repo.SaveChangesAsync();

        var byId = await repo.GetByIdAsync(c1.Id);
        byId.ShouldNotBeNull();
        byId!.Id.ShouldBe(c1.Id);

        var (items, total) = await repo.GetPagedAsync(1, 10);
        total.ShouldBe(1);
        items.ShouldNotBeEmpty();
    }

    [Fact]
    public async Task PropostaContratavelRepository_Add_Exists_GetAvailable()
    {
        await using var ctx = CreateInMemory();
        var repo = new PropostaContratavelRepository(ctx);
        var contratacaoRepo = new ContratacaoRepository(ctx);

        var propostaId = Guid.NewGuid();
        await repo.AddAsync(new PropostaContratavel(propostaId));
        await repo.SaveChangesAsync();

        (await repo.ExistsAsync(propostaId)).ShouldBeTrue();

        // Sem contratacao, deve estar disponivel
        var available = await repo.GetAvailableForContractAsync();
        available.ShouldContain(x => x.PropostaId == propostaId);

        // Quando existir contratacao para a proposta, nao deve estar disponivel
        await contratacaoRepo.AddAsync(new Contratacao(propostaId, DateTimeOffset.UtcNow));
        await contratacaoRepo.SaveChangesAsync();

        var available2 = await repo.GetAvailableForContractAsync();
        available2.ShouldNotContain(x => x.PropostaId == propostaId);
    }
}
