namespace PPO.Core.Entities;

public class RequestDocument
{
    public Guid Id { get; set; }

    // Polymorphic references — only one will be set
    public Guid? DismissalRequestId { get; set; }
    public DismissalRequest? DismissalRequest { get; set; }

    public Guid? PensionProposalId { get; set; }
    public PensionProposal? PensionProposal { get; set; }

    public Guid? MppRequestId { get; set; }
    public MppRequest? MppRequest { get; set; }

    public string NamaDocument { get; set; } = string.Empty;
    public string? FilePath { get; set; }
    public bool IsUploaded { get; set; } = false;
    public DateTime? UploadedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
