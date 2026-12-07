using System.Linq.Expressions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using CampusAssets.Domain.Contracts;
using CampusAssets.Domain.Model;
using CampusAssets.Infrastructure.Data;

namespace CampusAssets.Infrastructure.Repository;

public abstract class CatalogRepository<TEntity, TInput, TView>(CatalogContext context)
    : ICatalogRepository<TInput, TView>
    where TEntity : CatalogEntity
    where TView : class
{
    protected CatalogContext Context { get; } = context;
    private DbSet<TEntity> Entries => Context.Set<TEntity>();
    protected abstract Expression<Func<TEntity, TView>> Projection { get; }
    protected abstract string Name(TView item);
    protected abstract bool Matches(TView item, string search);
    protected abstract TEntity CreateEntity(TInput input);
    protected abstract void Revise(TEntity entity, TInput input);
    protected virtual Task ValidateReferenceAsync(TInput input, CancellationToken token) => Task.CompletedTask;

    public async Task<IReadOnlyList<TView>> ListAsync(string? search, CancellationToken cancellationToken)
    {
        var items = await Entries.AsNoTracking().Select(Projection).ToListAsync(cancellationToken);
        var term = search?.Trim();
        return items.Where(item => string.IsNullOrEmpty(term) || Matches(item, term))
            .OrderBy(Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
    }

    public Task<TView?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        Entries.AsNoTracking().Where(item => item.Id == id).Select(Projection).SingleOrDefaultAsync(cancellationToken);

    public async Task<Guid> CreateAsync(TInput input, CancellationToken cancellationToken)
    {
        await ValidateReferenceAsync(input, cancellationToken);
        var entity = CreateEntity(input);
        Entries.Add(entity);
        await SaveAsync(cancellationToken);
        return entity.Id;
    }

    public async Task<bool> UpdateAsync(Guid id, TInput input, CancellationToken cancellationToken)
    {
        var entity = await Entries.FindAsync([id], cancellationToken);
        if (entity is null)
            return false;

        await ValidateReferenceAsync(input, cancellationToken);
        Revise(entity, input);
        return await SaveAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await Entries.FindAsync([id], cancellationToken);
        if (entity is null)
            return false;

        Entries.Remove(entity);
        return await SaveAsync(cancellationToken);
    }

    protected static bool Contains(string value, string search) =>
        value.Contains(search, StringComparison.OrdinalIgnoreCase);

    private async Task<bool> SaveAsync(CancellationToken token)
    {
        try
        {
            await Context.SaveChangesAsync(token);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
        catch (DbUpdateException error) when (error.InnerException is SqliteException
            { SqliteExtendedErrorCode: 1555 or 2067 })
        {
            throw new CatalogConflictException("Запись с таким кодом уже существует.", error);
        }
        catch (DbUpdateException error) when (error.InnerException is SqliteException
            { SqliteExtendedErrorCode: 787 or 1811 })
        {
            throw new CatalogConflictException("Связанные записи препятствуют изменению. Обновите список и проверьте связи.", error);
        }
    }
}
