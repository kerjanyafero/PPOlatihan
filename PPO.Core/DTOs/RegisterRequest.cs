using PPO.Core.Enums;

namespace PPO.Core.DTOs;

public record RegisterRequest(
    string Username,
    string Password,
    UserRole Role,
    Guid? EmployeeId
);
