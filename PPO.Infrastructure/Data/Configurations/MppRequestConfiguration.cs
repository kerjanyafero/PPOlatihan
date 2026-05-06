using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PPO.Core.Entities;

namespace PPO.Infrastructure.Data.Configurations;

public class MppRequestConfiguration : IEntityTypeConfiguration<MppRequest>
{
    public void Configure(EntityTypeBuilder<MppRequest> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Status).HasConversion<string>().IsRequired();

        builder.HasOne(m => m.Employee)
            .WithMany(e => e.MppRequests)
            .HasForeignKey(m => m.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable("mpp_requests");
    }
}
