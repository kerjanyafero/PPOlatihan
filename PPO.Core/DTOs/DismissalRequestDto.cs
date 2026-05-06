using PPO.Core.Enums;

namespace PPO.Core.DTOs;

// --- Response DTO: what the API sends back ---
public record DismissalRequestDto(
    Guid Id,
    Guid EmployeeId,
    string NamaPegawai,
    string NipPegawai,
    DismissalType JenisPemberhentian,
    string JenisPemberhentianLabel,
    PensionRight? HakPensiun,
    RequestStatus Status,
    string StatusLabel,
    string? AlasanPermohonan,
    DateOnly? TanggalEfektif,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    IReadOnlyList<WorkflowStepDto> WorkflowSteps
);

// --- Workflow step (audit trail entry) ---
public record WorkflowStepDto(
    Guid Id,
    UserRole ActorRole,
    string Action,
    string? Catatan,
    DateTime CreatedAt
);

// --- Request: employee submits a new dismissal request ---
public record CreateDismissalRequest(
    Guid EmployeeId,
    DismissalType JenisPemberhentian,
    string? AlasanPermohonan,
    DateOnly? TanggalEfektif
);

// --- Request: a reviewer takes an action (approve/reject/etc.) ---
public record ReviewDismissalRequest(
    string Action,          // "Approved", "Rejected", "Verified", "Returned"
    string? Catatan         // Optional notes
);
