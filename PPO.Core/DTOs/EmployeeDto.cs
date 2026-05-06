namespace PPO.Core.DTOs;

public record EmployeeDto(
    Guid Id,
    string Nip,
    string Nama,
    string Email,
    string UnitKerja,
    string Jabatan,
    string Golongan,
    DateOnly TanggalLahir,
    DateOnly TanggalMulaiBekerja,
    DateOnly? BatasUsiaPensiun,
    bool IsActive,
    DateOnly? TanggalPensiunEfektif,
    Guid? AtasanLangsungId,
    string? NamaAtasan,
    int MasaKerjaTahun,
    int UsiaSaatIni,
    int? BulanMenujuBup
);
