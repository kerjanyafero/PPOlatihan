using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PPO.Core.Entities;

namespace PPO.Infrastructure.Data.Configurations;

public class WorkflowStepConfiguration : IEntityTypeConfiguration<WorkflowStep>
{
    public void Configure(EntityTypeBuilder<WorkflowStep> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Property(w => w.ActorRole).HasConversion<string>().IsRequired();
        builder.Property(w => w.Action).IsRequired().HasMaxLength(100);
        builder.Property(w => w.Catatan).HasMaxLength(2000);

        builder.HasOne(w => w.DismissalRequest)
            .WithMany(d => d.WorkflowSteps)
            .HasForeignKey(w => w.DismissalRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(w => w.PensionProposal)
            .WithMany(p => p.WorkflowSteps)
            .HasForeignKey(w => w.PensionProposalId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(w => w.MppRequest)
            .WithMany(m => m.WorkflowSteps)
            .HasForeignKey(w => w.MppRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("workflow_steps");
    }
}
