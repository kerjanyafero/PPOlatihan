using PPO.Core.Enums;

namespace PPO.Core.Entities;

public class PensionProposal
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public Guid? DismissalRequestId { get; set; }
    public DismissalRequest? DismissalRequest { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Draft;
    public DateOnly TanggalMulaiPensiun { get; set; }       // TMT pensiun
    public string? NomorPertek { get; set; }                 // BKN technical approval number
    public DateOnly? TanggalPertek { get; set; }
    public string? NomorSk { get; set; }                     // Final pension SK number
    public DateOnly? TanggalSk { get; set; }

    public bool TaspenClaimSent { get; set; } = false;
    public DateTime? TaspenClaimSentAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<WorkflowStep> WorkflowSteps { get; set; } = [];
    public ICollection<RequestDocument> Documents { get; set; } = [];
}
