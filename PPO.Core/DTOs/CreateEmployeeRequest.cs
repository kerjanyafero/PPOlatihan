namespace PPO.Core.DTOs;

public record CreateEmployeeRequest(
    string Nip,
    string Nama,
    string Email,
    string UnitKerja,
    string Jabatan,
    string Golongan,
    DateOnly TanggalLahir,
    DateOnly TanggalMulaiBekerja,
    int BupUmur,
    Guid? AtasanLangsungId
);
