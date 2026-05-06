using PPO.Core.Enums;

namespace PPO.Core.Entities;

public class AppUser
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;

    public Guid? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}
