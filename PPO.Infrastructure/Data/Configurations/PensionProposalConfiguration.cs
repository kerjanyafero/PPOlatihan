using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PPO.Core.Entities;

namespace PPO.Infrastructure.Data.Configurations;

public class PensionProposalConfiguration : IEntityTypeConfiguration<PensionProposal>
{
    public void Configure(EntityTypeBuilder<PensionProposal> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Status).HasConversion<string>().IsRequired();
        builder.Property(p => p.NomorPertek).HasMaxLength(100);
        builder.Property(p => p.NomorSk).HasMaxLength(100);

        builder.HasOne(p => p.Employee)
            .WithMany(e => e.PensionProposals)
            .HasForeignKey(p => p.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.DismissalRequest)
            .WithMany()
            .HasForeignKey(p => p.DismissalRequestId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.ToTable("pension_proposals");
    }
}
