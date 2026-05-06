using PPO.Core.Enums;

namespace PPO.Core.Entities;

/// <summary>
/// Masa Persiapan Pensiun — pension preparation period request (PB-05, KF-13/23)
/// </summary>
public class MppRequest
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public MppStatus Status { get; set; } = MppStatus.Draft;
    public DateOnly TanggalMulaiMpp { get; set; }
    public DateOnly TanggalSelesaiMpp { get; set; }
    public bool WithFlexibleWork { get; set; } = false;     // KF-23: flexible work during MPP

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<WorkflowStep> WorkflowSteps { get; set; } = [];
    public ICollection<RequestDocument> Documents { get; set; } = [];
}
