using PPO.Core.Entities;

namespace PPO.Core.Interfaces;

public interface ITokenService
{
    string GenerateToken(AppUser user);
    DateTime GetExpiry();
}
