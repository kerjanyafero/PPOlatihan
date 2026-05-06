namespace PPO.Core.DTOs;

public record UpdateEmployeeRequest(
    string Nama,
    string Email,
    string UnitKerja,
    string Jabatan,
    string Golongan,
    int BupUmur,
    Guid? AtasanLangsungId
);
