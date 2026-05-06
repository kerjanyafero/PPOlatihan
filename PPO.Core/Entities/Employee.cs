using PPO.Core.Enums;

namespace PPO.Core.Entities;

public class Employee
{
    public Guid Id { get; set; }
    public string Nip { get; set; } = string.Empty;          // Nomor Induk Pegawai
    public string Nama { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UnitKerja { get; set; } = string.Empty;
    public string Jabatan { get; set; } = string.Empty;
    public string Golongan { get; set; } = string.Empty;      // Pangkat/golongan ruang
    public DateOnly TanggalLahir { get; set; }
    public DateOnly TanggalMulaiBekerja { get; set; }
    public DateOnly? BatasUsiaPensiun { get; set; }           // BUP — auto-calculated
    public bool IsActive { get; set; } = true;
    public DateOnly? TanggalPensiunEfektif { get; set; }      // TMT pensiun
    public DateOnly? TanggalAksesKadaluarsa { get; set; }     // KF-24: 12 months after TMT

    public Guid? AtasanLangsungId { get; set; }
    public Employee? AtasanLangsung { get; set; }

    public ICollection<DismissalRequest> DismissalRequests { get; set; } = [];
    public ICollection<MppRequest> MppRequests { get; set; } = [];
    public ICollection<PensionProposal> PensionProposals { get; set; } = [];
}
