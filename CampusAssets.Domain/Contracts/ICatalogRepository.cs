namespace CampusAssets.Domain.Contracts;

public interface ICatalogRepository<TInput, TView> where TView : class
{
    Task<IReadOnlyList<TView>> ListAsync(string? search, CancellationToken cancellationToken);
    Task<TView?> FindAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> CreateAsync(TInput input, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Guid id, TInput input, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public sealed class CatalogConflictException(string message, Exception cause) : Exception(message, cause);

public sealed class InvalidReferenceException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;
}
