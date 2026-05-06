using Microsoft.EntityFrameworkCore;
using PPO.Core.Entities;

namespace PPO.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<DismissalRequest> DismissalRequests => Set<DismissalRequest>();
    public DbSet<PensionProposal> PensionProposals => Set<PensionProposal>();
    public DbSet<MppRequest> MppRequests => Set<MppRequest>();
    public DbSet<WorkflowStep> WorkflowSteps => Set<WorkflowStep>();
    public DbSet<RequestDocument> RequestDocuments => Set<RequestDocument>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
