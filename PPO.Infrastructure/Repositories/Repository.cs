using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PPO.Core.Interfaces;
using PPO.Infrastructure.Data;

namespace PPO.Infrastructure.Repositories;

public class Repository<T>(AppDbContext ctx) : IRepository<T> where T : class
{
    protected readonly AppDbContext _ctx = ctx;

    public Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _ctx.Set<T>().FindAsync([id], ct).AsTask();

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default) =>
        await _ctx.Set<T>().AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default) =>
        await _ctx.Set<T>().AsNoTracking().Where(predicate).ToListAsync(ct);

    public async Task AddAsync(T entity, CancellationToken ct = default) =>
        await _ctx.Set<T>().AddAsync(entity, ct);

    public void Update(T entity) => _ctx.Set<T>().Update(entity);
    public void Remove(T entity) => _ctx.Set<T>().Remove(entity);
}
