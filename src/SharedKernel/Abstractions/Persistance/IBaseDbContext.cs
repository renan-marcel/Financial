namespace SharedKernel.Abstractions.Persistance;

public interface IBaseDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
