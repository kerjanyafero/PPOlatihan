using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PPO.Core.DTOs;
using PPO.Core.Entities;
using PPO.Core.Exceptions;
using PPO.Core.Interfaces;
using PPO.Infrastructure.Data;

namespace PPO.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController(AppDbContext db, ITokenService tokenService, IUnitOfWork uow) : ControllerBase
{
    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken ct)
    {
        var user = await db.AppUsers
            .Include(u => u.Employee)
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive, ct);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new { error = "Username atau password salah." });

        return Ok(new LoginResponse(
            Token: tokenService.GenerateToken(user),
            Username: user.Username,
            Role: user.Role,
            EmployeeId: user.EmployeeId,
            NamaPegawai: user.Employee?.Nama,
            ExpiresAt: tokenService.GetExpiry()
        ));
    }

    // POST /api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken ct)
    {
        if (await db.AppUsers.AnyAsync(u => u.Username == request.Username, ct))
            return Conflict(new { error = $"Username '{request.Username}' sudah digunakan." });

        if (request.EmployeeId.HasValue &&
            !await db.Employees.AnyAsync(e => e.Id == request.EmployeeId, ct))
            throw new NotFoundException("Pegawai tidak ditemukan.");

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = request.Role,
            EmployeeId = request.EmployeeId
        };

        await db.AppUsers.AddAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return Created($"/api/auth/users/{user.Id}", new { user.Id, user.Username, user.Role });
    }

    // GET /api/auth/me  — returns current user info from JWT
    [HttpGet("me")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)
                  ?? User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);

        if (userId is null) return Unauthorized();

        var user = await db.AppUsers
            .Include(u => u.Employee)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == Guid.Parse(userId.Value), ct);

        if (user is null) return Unauthorized();

        return Ok(new
        {
            user.Id,
            user.Username,
            user.Role,
            user.EmployeeId,
            NamaPegawai = user.Employee?.Nama
        });
    }
}
