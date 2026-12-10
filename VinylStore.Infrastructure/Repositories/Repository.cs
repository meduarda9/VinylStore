using Microsoft.EntityFrameworkCore;
using VinylStore.Domain.Interfaces;
using VinylStore.Infrastructure.Data;

namespace VinylStore.Infrastructure.Repositories;

public class Repository<T>(VinylStoreDbContext context) : IRepository<T> where T : class
{
    protected readonly VinylStoreDbContext Context = context;
    protected DbSet<T> Set => Context.Set<T>();

    public virtual Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Set.AsNoTracking().ToListAsync(cancellationToken);

    public virtual Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Set.FindAsync([id], cancellationToken).AsTask();

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default) =>
        await Set.AddAsync(entity, cancellationToken);

    public void Update(T entity) => Set.Update(entity);
    public void Remove(T entity) => Set.Remove(entity);

    public Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        Context.SaveChangesAsync(cancellationToken).ContinueWith(t => t.Result > 0, cancellationToken);
}
