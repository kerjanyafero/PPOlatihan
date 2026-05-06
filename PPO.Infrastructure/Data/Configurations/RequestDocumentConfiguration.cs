using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PPO.Core.Entities;

namespace PPO.Infrastructure.Data.Configurations;

public class RequestDocumentConfiguration : IEntityTypeConfiguration<RequestDocument>
{
    public void Configure(EntityTypeBuilder<RequestDocument> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.NamaDocument).IsRequired().HasMaxLength(300);
        builder.Property(d => d.FilePath).HasMaxLength(500);

        builder.HasOne(d => d.DismissalRequest)
            .WithMany(r => r.Documents)
            .HasForeignKey(d => d.DismissalRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(d => d.PensionProposal)
            .WithMany(p => p.Documents)
            .HasForeignKey(d => d.PensionProposalId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(d => d.MppRequest)
            .WithMany(m => m.Documents)
            .HasForeignKey(d => d.MppRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("request_documents");
    }
}
