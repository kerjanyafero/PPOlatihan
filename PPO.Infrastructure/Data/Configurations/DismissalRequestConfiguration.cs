using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PPO.Core.Entities;

namespace PPO.Infrastructure.Data.Configurations;

public class DismissalRequestConfiguration : IEntityTypeConfiguration<DismissalRequest>
{
    public void Configure(EntityTypeBuilder<DismissalRequest> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.JenisPemberhentian).HasConversion<string>().IsRequired();
        builder.Property(d => d.HakPensiun).HasConversion<string>();
        builder.Property(d => d.Status).HasConversion<string>().IsRequired();
        builder.Property(d => d.AlasanPermohonan).HasMaxLength(2000);

        builder.HasOne(d => d.Employee)
            .WithMany(e => e.DismissalRequests)
            .HasForeignKey(d => d.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable("dismissal_requests");
    }
}
