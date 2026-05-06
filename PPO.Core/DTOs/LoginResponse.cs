using PPO.Core.Enums;

namespace PPO.Core.DTOs;

public record LoginResponse(
    string Token,
    string Username,
    UserRole Role,
    Guid? EmployeeId,
    string? NamaPegawai,
    DateTime ExpiresAt
);
