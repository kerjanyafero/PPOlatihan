using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PPO.Core.DTOs;
using PPO.Core.Entities;
using PPO.Core.Enums;
using PPO.Core.Exceptions;
using PPO.Core.Interfaces;
using PPO.Infrastructure.Data;

namespace PPO.Api.Controllers;

[ApiController]
[Route("api/dismissal-requests")]
[Produces("application/json")]
[Authorize]
public class DismissalRequestsController(AppDbContext db, IUnitOfWork uow) : ControllerBase
{
    // -------------------------------------------------------------------------
    // GET /api/dismissal-requests
    // Returns all requests. Pegawai sees only their own; others see all.
    // -------------------------------------------------------------------------
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DismissalRequestDto>>> GetAll(
        [FromQuery] RequestStatus? status,
        CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var userRole = GetCurrentUserRole();
        var user = await db.AppUsers.FindAsync([userId], ct)
            ?? throw new NotFoundException("User tidak ditemukan.");

        var query = db.DismissalRequests
            .Include(d => d.Employee)
            .Include(d => d.WorkflowSteps)
            .AsNoTracking();

        // Pegawai can only see their own requests
        if (userRole == UserRole.Pegawai)
            query = query.Where(d => d.EmployeeId == user.EmployeeId);

        if (status.HasValue)
            query = query.Where(d => d.Status == status.Value);

        var list = await query.OrderByDescending(d => d.CreatedAt).ToListAsync(ct);
        return Ok(list.Select(ToDto));
    }

    // -------------------------------------------------------------------------
    // GET /api/dismissal-requests/{id}
    // -------------------------------------------------------------------------
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DismissalRequestDto>> GetById(Guid id, CancellationToken ct)
    {
        var req = await LoadRequest(id, ct);
        return Ok(ToDto(req));
    }

    // -------------------------------------------------------------------------
    // POST /api/dismissal-requests
    // STEP 1 — Pegawai submits the request.
    // Business rule: only AtasPermintaanSendiri is self-submitted.
    // DHP eligibility is auto-calculated here.
    // -------------------------------------------------------------------------
    [HttpPost]
    [Authorize(Roles = "Pegawai")]
    public async Task<ActionResult<DismissalRequestDto>> Create(
        [FromBody] CreateDismissalRequest request,
        CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var user = await db.AppUsers.FindAsync([userId], ct)
            ?? throw new NotFoundException("User tidak ditemukan.");

        // Pegawai can only submit for themselves
        if (user.EmployeeId != request.EmployeeId)
            return Forbid();

        var employee = await db.Employees.FindAsync([request.EmployeeId], ct)
            ?? throw new NotFoundException("Pegawai tidak ditemukan.");

        if (!employee.IsActive)
            throw new BusinessRuleException("Pegawai sudah tidak aktif.");

        if (await db.DismissalRequests.AnyAsync(
            d => d.EmployeeId == request.EmployeeId
              && d.Status != RequestStatus.Rejected
              && d.Status != RequestStatus.Cancelled, ct))
        {
            throw new BusinessRuleException("Pegawai sudah memiliki pengajuan aktif.");
        }

        // --- DHP/THP eligibility check ---
        // DHP (With Pension Rights): age ≥ 50 AND service ≥ 20 years
        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - employee.TanggalLahir.Year
            - (today < employee.TanggalLahir.AddYears(today.Year - employee.TanggalLahir.Year) ? 1 : 0);
        var serviceYears = today.Year - employee.TanggalMulaiBekerja.Year
            - (today < employee.TanggalMulaiBekerja.AddYears(today.Year - employee.TanggalMulaiBekerja.Year) ? 1 : 0);

        PensionRight? hakPensiun = null;
        if (request.JenisPemberhentian == DismissalType.AtasPermintaanSendiri)
        {
            hakPensiun = (age >= 50 && serviceYears >= 20) ? PensionRight.DHP : PensionRight.THP;
        }

        var dismissal = new DismissalRequest
        {
            Id = Guid.NewGuid(),
            EmployeeId = request.EmployeeId,
            JenisPemberhentian = request.JenisPemberhentian,
            HakPensiun = hakPensiun,
            AlasanPermohonan = request.AlasanPermohonan,
            TanggalEfektif = request.TanggalEfektif,
            Status = RequestStatus.SubmittedByEmployee
        };

        db.DismissalRequests.Add(dismissal);

        db.WorkflowSteps.Add(new WorkflowStep
        {
            Id = Guid.NewGuid(),
            DismissalRequestId = dismissal.Id,
            ActorRole = UserRole.Pegawai,
            ActorUserId = userId,
            Action = "Submitted",
            Catatan = request.AlasanPermohonan
        });

        await uow.SaveChangesAsync(ct);

        var created = await LoadRequest(dismissal.Id, ct);
        return CreatedAtAction(nameof(GetById), new { id = dismissal.Id }, ToDto(created));
    }

    // -------------------------------------------------------------------------
    // POST /api/dismissal-requests/{id}/verify-supervisor
    // STEP 2 — Atasan Langsung verifies or returns the request.
    // -------------------------------------------------------------------------
    [HttpPost("{id:guid}/verify-supervisor")]
    [Authorize(Roles = "AtasanLangsung")]
    public async Task<ActionResult<DismissalRequestDto>> VerifyBySupervisor(
        Guid id,
        [FromBody] ReviewDismissalRequest review,
        CancellationToken ct)
    {
        var req = await LoadRequest(id, ct);
        GuardStatus(req, RequestStatus.SubmittedByEmployee);

        req.Status = review.Action == "Rejected"
            ? RequestStatus.Rejected
            : RequestStatus.VerifiedBySupervisor;

        await RecordStep(req, UserRole.AtasanLangsung, review, ct);
        return Ok(ToDto(req));
    }

    // -------------------------------------------------------------------------
    // POST /api/dismissal-requests/{id}/verify-hr-unit
    // STEP 3 — UP SDM unit verifies.
    // -------------------------------------------------------------------------
    [HttpPost("{id:guid}/verify-hr-unit")]
    [Authorize(Roles = "UpSdm")]
    public async Task<ActionResult<DismissalRequestDto>> VerifyByHrUnit(
        Guid id,
        [FromBody] ReviewDismissalRequest review,
        CancellationToken ct)
    {
        var req = await LoadRequest(id, ct);
        GuardStatus(req, RequestStatus.VerifiedBySupervisor);

        req.Status = review.Action == "Rejected"
            ? RequestStatus.Rejected
            : RequestStatus.VerifiedByHrUnit;

        await RecordStep(req, UserRole.UpSdm, review, ct);
        return Ok(ToDto(req));
    }

    // -------------------------------------------------------------------------
    // POST /api/dismissal-requests/{id}/approve-unit-head
    // STEP 4 — Pimpinan Unit Pengusul approves.
    // -------------------------------------------------------------------------
    [HttpPost("{id:guid}/approve-unit-head")]
    [Authorize(Roles = "PimpinanUnitPengusul")]
    public async Task<ActionResult<DismissalRequestDto>> ApproveByUnitHead(
        Guid id,
        [FromBody] ReviewDismissalRequest review,
        CancellationToken ct)
    {
        var req = await LoadRequest(id, ct);
        GuardStatus(req, RequestStatus.VerifiedByHrUnit);

        req.Status = review.Action == "Rejected"
            ? RequestStatus.Rejected
            : RequestStatus.ApprovedByUnitHead;

        await RecordStep(req, UserRole.PimpinanUnitPengusul, review, ct);
        return Ok(ToDto(req));
    }

    // -------------------------------------------------------------------------
    // POST /api/dismissal-requests/{id}/verify-central-hr
    // STEP 5 — UP SDM Pusat verifies and optionally submits to BKN.
    // -------------------------------------------------------------------------
    [HttpPost("{id:guid}/verify-central-hr")]
    [Authorize(Roles = "UpSdmPusat")]
    public async Task<ActionResult<DismissalRequestDto>> VerifyByCentralHr(
        Guid id,
        [FromBody] ReviewDismissalRequest review,
        CancellationToken ct)
    {
        var req = await LoadRequest(id, ct);
        GuardStatus(req, RequestStatus.ApprovedByUnitHead);

        req.Status = review.Action == "Rejected"
            ? RequestStatus.Rejected
            : RequestStatus.VerifiedByCentralHr;

        await RecordStep(req, UserRole.UpSdmPusat, review, ct);
        return Ok(ToDto(req));
    }

    // -------------------------------------------------------------------------
    // POST /api/dismissal-requests/{id}/issue-sk
    // STEP 6 — PPK/PYB issues the SK (decree). Final step.
    // Also soft-deactivates the employee and sets TanggalPensiunEfektif.
    // -------------------------------------------------------------------------
    [HttpPost("{id:guid}/issue-sk")]
    [Authorize(Roles = "PybDanPpk")]
    public async Task<ActionResult<DismissalRequestDto>> IssueSk(
        Guid id,
        [FromBody] ReviewDismissalRequest review,
        CancellationToken ct)
    {
        var req = await LoadRequest(id, ct);
        GuardStatus(req, RequestStatus.VerifiedByCentralHr);

        if (review.Action == "Rejected")
        {
            req.Status = RequestStatus.Rejected;
        }
        else
        {
            req.Status = RequestStatus.SkIssued;

            // Deactivate the employee and record the effective dismissal date
            var employee = await db.Employees.FindAsync([req.EmployeeId], ct)!;
            if (employee is not null)
            {
                employee.IsActive = false;
                employee.TanggalPensiunEfektif = req.TanggalEfektif;
                if (req.TanggalEfektif.HasValue)
                    employee.TanggalAksesKadaluarsa = req.TanggalEfektif.Value.AddYears(1);
            }
        }

        await RecordStep(req, UserRole.PybDanPpk, review, ct);
        return Ok(ToDto(req));
    }

    // -------------------------------------------------------------------------
    // DELETE /api/dismissal-requests/{id} — Pegawai cancels a draft/submitted request
    // -------------------------------------------------------------------------
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Pegawai")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        var req = await LoadRequest(id, ct);

        if (req.Status != RequestStatus.Draft && req.Status != RequestStatus.SubmittedByEmployee)
            throw new BusinessRuleException("Pengajuan tidak dapat dibatalkan setelah proses verifikasi dimulai.");

        req.Status = RequestStatus.Cancelled;
        req.UpdatedAt = DateTime.UtcNow;
        await uow.SaveChangesAsync(ct);
        return NoContent();
    }

    // =========================================================================
    // Private helpers
    // =========================================================================

    private async Task<DismissalRequest> LoadRequest(Guid id, CancellationToken ct)
    {
        var req = await db.DismissalRequests
            .Include(d => d.Employee)
            .Include(d => d.WorkflowSteps.OrderBy(w => w.CreatedAt))
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        return req ?? throw new NotFoundException($"Pengajuan dengan ID {id} tidak ditemukan.");
    }

    private static void GuardStatus(DismissalRequest req, RequestStatus expected)
    {
        if (req.Status != expected)
            throw new BusinessRuleException(
                $"Aksi ini tidak valid. Status saat ini: {req.Status}, diperlukan: {expected}.");
    }

    private async Task RecordStep(
        DismissalRequest req,
        UserRole role,
        ReviewDismissalRequest review,
        CancellationToken ct)
    {
        req.UpdatedAt = DateTime.UtcNow;

        db.WorkflowSteps.Add(new WorkflowStep
        {
            Id = Guid.NewGuid(),
            DismissalRequestId = req.Id,
            ActorRole = role,
            ActorUserId = GetCurrentUserId(),
            Action = review.Action,
            Catatan = review.Catatan
        });

        await uow.SaveChangesAsync(ct);
    }

    private Guid GetCurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID tidak ditemukan di token.");
        return Guid.Parse(sub);
    }

    private UserRole GetCurrentUserRole()
    {
        var role = User.FindFirstValue(ClaimTypes.Role)
            ?? throw new UnauthorizedAccessException("Role tidak ditemukan di token.");
        return Enum.Parse<UserRole>(role);
    }

    // =========================================================================
    // Mapping: entity → DTO
    // =========================================================================
    private static DismissalRequestDto ToDto(DismissalRequest d) => new(
        Id: d.Id,
        EmployeeId: d.EmployeeId,
        NamaPegawai: d.Employee.Nama,
        NipPegawai: d.Employee.Nip,
        JenisPemberhentian: d.JenisPemberhentian,
        JenisPemberhentianLabel: d.JenisPemberhentian switch
        {
            DismissalType.AtasPermintaanSendiri => "Atas Permintaan Sendiri",
            DismissalType.MeninggalTewasHilang => "Meninggal / Tewas / Hilang",
            DismissalType.TidakCakapJasmaniRohani => "Tidak Cakap Jasmani/Rohani",
            DismissalType.PerampinganOrganisasi => "Perampingan Organisasi",
            DismissalType.MencapaiBUP => "Mencapai Batas Usia Pensiun",
            DismissalType.PemberhentianLainnya => "Pemberhentian Lainnya",
            _ => d.JenisPemberhentian.ToString()
        },
        HakPensiun: d.HakPensiun,
        Status: d.Status,
        StatusLabel: d.Status switch
        {
            RequestStatus.Draft => "Draf",
            RequestStatus.SubmittedByEmployee => "Diajukan Pegawai",
            RequestStatus.VerifiedBySupervisor => "Diverifikasi Atasan",
            RequestStatus.VerifiedByHrUnit => "Diverifikasi UP SDM Unit",
            RequestStatus.ApprovedByUnitHead => "Disetujui Pimpinan Unit",
            RequestStatus.VerifiedByCentralHr => "Diverifikasi UP SDM Pusat",
            RequestStatus.SubmittedToBkn => "Dikirim ke BKN",
            RequestStatus.PertekIssuedByBkn => "Pertek BKN Terbit",
            RequestStatus.SkIssued => "SK Terbit",
            RequestStatus.Rejected => "Ditolak",
            RequestStatus.Postponed => "Ditangguhkan",
            RequestStatus.Cancelled => "Dibatalkan",
            _ => d.Status.ToString()
        },
        AlasanPermohonan: d.AlasanPermohonan,
        TanggalEfektif: d.TanggalEfektif,
        CreatedAt: d.CreatedAt,
        UpdatedAt: d.UpdatedAt,
        WorkflowSteps: d.WorkflowSteps.Select(w => new WorkflowStepDto(
            Id: w.Id,
            ActorRole: w.ActorRole,
            Action: w.Action,
            Catatan: w.Catatan,
            CreatedAt: w.CreatedAt
        )).ToList()
    );
}
