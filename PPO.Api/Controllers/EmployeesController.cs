using Microsoft.AspNetCore.Authorization;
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
public class EmployeesController(AppDbContext db, IUnitOfWork uow) : ControllerBase
{
    // GET /api/employees?unitKerja=...&search=...
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EmployeeDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? unitKerja,
        [FromQuery] bool? isActive,
        CancellationToken ct)
    {
        var query = db.Employees
            .Include(e => e.AtasanLangsung)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(e => EF.Functions.ILike(e.Nama, $"%{search}%")
                                  || EF.Functions.ILike(e.Nip, $"%{search}%"));

        if (!string.IsNullOrWhiteSpace(unitKerja))
            query = query.Where(e => EF.Functions.ILike(e.UnitKerja, $"%{unitKerja}%"));

        if (isActive.HasValue)
            query = query.Where(e => e.IsActive == isActive.Value);

        var employees = await query.OrderBy(e => e.Nama).ToListAsync(ct);
        return Ok(employees.Select(ToDto));
    }

    // GET /api/employees/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EmployeeDto>> GetById(Guid id, CancellationToken ct)
    {
        var e = await db.Employees
            .Include(e => e.AtasanLangsung)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        if (e is null) throw new NotFoundException($"Pegawai dengan ID {id} tidak ditemukan.");
        return Ok(ToDto(e));
    }

    // GET /api/employees/nip/{nip}
    [HttpGet("nip/{nip}")]
    public async Task<ActionResult<EmployeeDto>> GetByNip(string nip, CancellationToken ct)
    {
        var e = await db.Employees
            .Include(e => e.AtasanLangsung)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Nip == nip, ct);

        if (e is null) throw new NotFoundException($"Pegawai dengan NIP {nip} tidak ditemukan.");
        return Ok(ToDto(e));
    }

    // GET /api/employees/retiring?months=6
    // Nominative list — employees reaching BUP within N months (KF-09)
    [HttpGet("retiring")]
    public async Task<ActionResult<IReadOnlyList<EmployeeDto>>> GetRetiring(
        [FromQuery] int months = 6,
        CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var until = today.AddMonths(months);

        var employees = await db.Employees
            .Include(e => e.AtasanLangsung)
            .AsNoTracking()
            .Where(e => e.IsActive
                     && e.BatasUsiaPensiun.HasValue
                     && e.BatasUsiaPensiun.Value >= today
                     && e.BatasUsiaPensiun.Value <= until)
            .OrderBy(e => e.BatasUsiaPensiun)
            .ToListAsync(ct);

        return Ok(employees.Select(ToDto));
    }

    // POST /api/employees
    [HttpPost]
    [Authorize(Roles = "UpSdm,UpSdmPusat,PybDanPpk")]
    public async Task<ActionResult<EmployeeDto>> Create(
        [FromBody] CreateEmployeeRequest request,
        CancellationToken ct)
    {
        if (await db.Employees.AnyAsync(e => e.Nip == request.Nip, ct))
            return Conflict(new { error = $"NIP {request.Nip} sudah terdaftar." });

        if (await db.Employees.AnyAsync(e => e.Email == request.Email, ct))
            return Conflict(new { error = $"Email {request.Email} sudah terdaftar." });

        if (request.AtasanLangsungId.HasValue &&
            !await db.Employees.AnyAsync(e => e.Id == request.AtasanLangsungId, ct))
            throw new NotFoundException("Atasan langsung tidak ditemukan.");

        var bup = request.TanggalLahir.AddYears(request.BupUmur);

        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            Nip = request.Nip,
            Nama = request.Nama,
            Email = request.Email,
            UnitKerja = request.UnitKerja,
            Jabatan = request.Jabatan,
            Golongan = request.Golongan,
            TanggalLahir = request.TanggalLahir,
            TanggalMulaiBekerja = request.TanggalMulaiBekerja,
            BatasUsiaPensiun = bup,
            AtasanLangsungId = request.AtasanLangsungId
        };

        await db.Employees.AddAsync(employee, ct);
        await uow.SaveChangesAsync(ct);

        var created = await db.Employees
            .Include(e => e.AtasanLangsung)
            .FirstAsync(e => e.Id == employee.Id, ct);

        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, ToDto(created));
    }

    // PUT /api/employees/{id}
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "UpSdm,UpSdmPusat,PybDanPpk")]
    public async Task<ActionResult<EmployeeDto>> Update(
        Guid id,
        [FromBody] UpdateEmployeeRequest request,
        CancellationToken ct)
    {
        var employee = await db.Employees.FindAsync([id], ct);
        if (employee is null) throw new NotFoundException($"Pegawai dengan ID {id} tidak ditemukan.");

        if (await db.Employees.AnyAsync(e => e.Email == request.Email && e.Id != id, ct))
            return Conflict(new { error = $"Email {request.Email} sudah digunakan pegawai lain." });

        if (request.AtasanLangsungId.HasValue &&
            !await db.Employees.AnyAsync(e => e.Id == request.AtasanLangsungId, ct))
            throw new NotFoundException("Atasan langsung tidak ditemukan.");

        employee.Nama = request.Nama;
        employee.Email = request.Email;
        employee.UnitKerja = request.UnitKerja;
        employee.Jabatan = request.Jabatan;
        employee.Golongan = request.Golongan;
        employee.BatasUsiaPensiun = employee.TanggalLahir.AddYears(request.BupUmur);
        employee.AtasanLangsungId = request.AtasanLangsungId;

        await uow.SaveChangesAsync(ct);

        var updated = await db.Employees
            .Include(e => e.AtasanLangsung)
            .FirstAsync(e => e.Id == id, ct);

        return Ok(ToDto(updated));
    }

    // DELETE /api/employees/{id}  — soft delete
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "UpSdmPusat,PybDanPpk")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        var employee = await db.Employees.FindAsync([id], ct);
        if (employee is null) throw new NotFoundException($"Pegawai dengan ID {id} tidak ditemukan.");

        employee.IsActive = false;
        await uow.SaveChangesAsync(ct);
        return NoContent();
    }

    // --- mapping helper ---
    private static EmployeeDto ToDto(Employee e)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var usia = today.Year - e.TanggalLahir.Year
            - (today < e.TanggalLahir.AddYears(today.Year - e.TanggalLahir.Year) ? 1 : 0);
        var masaKerja = today.Year - e.TanggalMulaiBekerja.Year
            - (today < e.TanggalMulaiBekerja.AddYears(today.Year - e.TanggalMulaiBekerja.Year) ? 1 : 0);
        int? bulanMenujuBup = e.BatasUsiaPensiun.HasValue
            ? (int?)((e.BatasUsiaPensiun.Value.Year - today.Year) * 12
                     + e.BatasUsiaPensiun.Value.Month - today.Month)
            : null;

        return new EmployeeDto(
            Id: e.Id,
            Nip: e.Nip,
            Nama: e.Nama,
            Email: e.Email,
            UnitKerja: e.UnitKerja,
            Jabatan: e.Jabatan,
            Golongan: e.Golongan,
            TanggalLahir: e.TanggalLahir,
            TanggalMulaiBekerja: e.TanggalMulaiBekerja,
            BatasUsiaPensiun: e.BatasUsiaPensiun,
            IsActive: e.IsActive,
            TanggalPensiunEfektif: e.TanggalPensiunEfektif,
            AtasanLangsungId: e.AtasanLangsungId,
            NamaAtasan: e.AtasanLangsung?.Nama,
            MasaKerjaTahun: masaKerja,
            UsiaSaatIni: usia,
            BulanMenujuBup: bulanMenujuBup
        );
    }
}
