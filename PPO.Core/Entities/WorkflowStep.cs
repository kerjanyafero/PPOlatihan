using PPO.Core.Enums;

namespace PPO.Core.Entities;

public class WorkflowStep
{
    public Guid Id { get; set; }

    // Polymorphic references — only one will be set
    public Guid? DismissalRequestId { get; set; }
    public DismissalRequest? DismissalRequest { get; set; }

    public Guid? PensionProposalId { get; set; }
    public PensionProposal? PensionProposal { get; set; }

    public Guid? MppRequestId { get; set; }
    public MppRequest? MppRequest { get; set; }

    public UserRole ActorRole { get; set; }
    public Guid ActorUserId { get; set; }
    public string Action { get; set; } = string.Empty;      // e.g. "Verified", "Approved", "Rejected"
    public string? Catatan { get; set; }                    // Notes/comments
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
