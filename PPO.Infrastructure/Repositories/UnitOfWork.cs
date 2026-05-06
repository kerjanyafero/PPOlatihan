using PPO.Core.Interfaces;
using PPO.Infrastructure.Data;

namespace PPO.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext ctx) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        ctx.SaveChangesAsync(ct);
}
