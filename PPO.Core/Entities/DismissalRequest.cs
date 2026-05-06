using PPO.Core.Enums;

namespace PPO.Core.Entities;

public class DismissalRequest
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public DismissalType JenisPemberhentian { get; set; }
    public PensionRight? HakPensiun { get; set; }           // DHP / THP — nullable for non-pension types
    public RequestStatus Status { get; set; } = RequestStatus.Draft;
    public string? AlasanPermohonan { get; set; }

    public DateOnly? TanggalEfektif { get; set; }           // TMT pemberhentian
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<WorkflowStep> WorkflowSteps { get; set; } = [];
    public ICollection<RequestDocument> Documents { get; set; } = [];
}
