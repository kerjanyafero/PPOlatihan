using Microsoft.EntityFrameworkCore;
using PPO.Core.Entities;
using PPO.Core.Enums;

namespace PPO.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await SeedEmployeesAsync(db);
        await SeedUsersAsync(db);
    }

    private static async Task SeedEmployeesAsync(AppDbContext db)
    {
        if (await db.Employees.AnyAsync()) return;

        // --- Eselon II / Pimpinan (BUP 60) ---
        var direktur = new Employee
        {
            Id = Guid.Parse("11111111-0000-0000-0000-000000000001"),
            Nip = "196601011990011001",
            Nama = "Dr. Bambang Suryanto, M.M.",
            Email = "bambang.suryanto@kemenkeu.go.id",
            UnitKerja = "Direktorat Jenderal Pajak",
            Jabatan = "Direktur Peraturan Perpajakan I",
            Golongan = "IV/d",
            TanggalLahir = new DateOnly(1966, 1, 1),
            TanggalMulaiBekerja = new DateOnly(1990, 1, 1),
            BatasUsiaPensiun = new DateOnly(2026, 1, 1),   // BUP 60 — retiring very soon
            IsActive = true
        };

        var kepala = new Employee
        {
            Id = Guid.Parse("11111111-0000-0000-0000-000000000002"),
            Nip = "196803151992031002",
            Nama = "Siti Rahayu Wulandari, S.E., M.Si.",
            Email = "siti.rahayu@kemenkeu.go.id",
            UnitKerja = "Sekretariat Jenderal",
            Jabatan = "Kepala Biro Sumber Daya Manusia",
            Golongan = "IV/c",
            TanggalLahir = new DateOnly(1968, 3, 15),
            TanggalMulaiBekerja = new DateOnly(1992, 3, 1),
            BatasUsiaPensiun = new DateOnly(2028, 3, 15),   // BUP 60
            IsActive = true
        };

        // --- Fungsional Ahli Utama (BUP 65) ---
        var analisUtama = new Employee
        {
            Id = Guid.Parse("11111111-0000-0000-0000-000000000003"),
            Nip = "196505201988031003",
            Nama = "Prof. Ahmad Fauzan, Ph.D.",
            Email = "ahmad.fauzan@kemenkeu.go.id",
            UnitKerja = "Badan Kebijakan Fiskal",
            Jabatan = "Analis Kebijakan Ahli Utama",
            Golongan = "IV/e",
            TanggalLahir = new DateOnly(1965, 5, 20),
            TanggalMulaiBekerja = new DateOnly(1988, 3, 1),
            BatasUsiaPensiun = new DateOnly(2030, 5, 20),   // BUP 65
            IsActive = true
        };

        // --- Approaching BUP 58 in 3 months ---
        var today = DateOnly.FromDateTime(DateTime.Today);
        var bup3Bulan = today.AddMonths(3);
        var lahirBup3 = bup3Bulan.AddYears(-58);

        var segeraPensiun = new Employee
        {
            Id = Guid.Parse("11111111-0000-0000-0000-000000000004"),
            Nip = lahirBup3.ToString("yyyyMMdd") + "199103" + "1004",
            Nama = "Hendra Kusuma, S.H.",
            Email = "hendra.kusuma@kemenkeu.go.id",
            UnitKerja = "Direktorat Jenderal Bea dan Cukai",
            Jabatan = "Kepala Seksi Keberatan dan Banding",
            Golongan = "III/d",
            TanggalLahir = lahirBup3,
            TanggalMulaiBekerja = new DateOnly(1991, 3, 1),
            BatasUsiaPensiun = bup3Bulan,
            IsActive = true
        };

        // --- Approaching BUP 58 in 8 months ---
        var bup8Bulan = today.AddMonths(8);
        var lahirBup8 = bup8Bulan.AddYears(-58);

        var akanPensiun = new Employee
        {
            Id = Guid.Parse("11111111-0000-0000-0000-000000000005"),
            Nip = lahirBup8.ToString("yyyyMMdd") + "199209" + "2005",
            Nama = "Dewi Anggraeni, S.E.",
            Email = "dewi.anggraeni@kemenkeu.go.id",
            UnitKerja = "Direktorat Jenderal Perbendaharaan",
            Jabatan = "Kepala Seksi Pencairan Dana",
            Golongan = "III/c",
            TanggalLahir = lahirBup8,
            TanggalMulaiBekerja = new DateOnly(1992, 9, 1),
            BatasUsiaPensiun = bup8Bulan,
            IsActive = true
        };

        // --- Mid-career employees ---
        var pelaksana1 = new Employee
        {
            Id = Guid.Parse("11111111-0000-0000-0000-000000000006"),
            Nip = "198501102010011006",
            Nama = "Rizky Firmansyah, S.Kom.",
            Email = "rizky.firmansyah@kemenkeu.go.id",
            UnitKerja = "Pusat Sistem Informasi dan Teknologi Keuangan",
            Jabatan = "Pranata Komputer Ahli Muda",
            Golongan = "III/b",
            TanggalLahir = new DateOnly(1985, 1, 10),
            TanggalMulaiBekerja = new DateOnly(2010, 1, 1),
            BatasUsiaPensiun = new DateOnly(2043, 1, 10),
            IsActive = true
        };

        var pelaksana2 = new Employee
        {
            Id = Guid.Parse("11111111-0000-0000-0000-000000000007"),
            Nip = "199002282015022007",
            Nama = "Nur Laila Fitri, S.A.P.",
            Email = "nur.laila@kemenkeu.go.id",
            UnitKerja = "Sekretariat Jenderal",
            Jabatan = "Analis SDM Aparatur Ahli Pertama",
            Golongan = "III/a",
            TanggalLahir = new DateOnly(1990, 2, 28),
            TanggalMulaiBekerja = new DateOnly(2015, 2, 1),
            BatasUsiaPensiun = new DateOnly(2048, 2, 28),
            IsActive = true
        };

        var pelaksana3 = new Employee
        {
            Id = Guid.Parse("11111111-0000-0000-0000-000000000008"),
            Nip = "197808122003121008",
            Nama = "Wahyu Prasetyo, S.H., M.H.",
            Email = "wahyu.prasetyo@kemenkeu.go.id",
            UnitKerja = "Inspektorat Jenderal",
            Jabatan = "Auditor Ahli Madya",
            Golongan = "IV/a",
            TanggalLahir = new DateOnly(1978, 8, 12),
            TanggalMulaiBekerja = new DateOnly(2003, 12, 1),
            BatasUsiaPensiun = new DateOnly(2038, 8, 12),
            IsActive = true
        };

        // --- Already retired / inactive ---
        var purnatugas = new Employee
        {
            Id = Guid.Parse("11111111-0000-0000-0000-000000000009"),
            Nip = "196206101990061009",
            Nama = "Soegijarto Hadisaputro",
            Email = "soegijarto@kemenkeu.go.id",
            UnitKerja = "Direktorat Jenderal Pajak",
            Jabatan = "Pensiun — Kepala Kanwil DJP Jawa Tengah",
            Golongan = "IV/c",
            TanggalLahir = new DateOnly(1962, 6, 10),
            TanggalMulaiBekerja = new DateOnly(1990, 6, 1),
            BatasUsiaPensiun = new DateOnly(2022, 6, 10),
            TanggalPensiunEfektif = new DateOnly(2022, 7, 1),
            TanggalAksesKadaluarsa = new DateOnly(2023, 7, 1),
            IsActive = false
        };

        // --- Young employee ---
        var muda = new Employee
        {
            Id = Guid.Parse("11111111-0000-0000-0000-000000000010"),
            Nip = "199809042022091010",
            Nama = "Alya Zahra Putri, S.E.",
            Email = "alya.zahra@kemenkeu.go.id",
            UnitKerja = "Direktorat Jenderal Pajak",
            Jabatan = "Pelaksana — Staf Administrasi",
            Golongan = "II/c",
            TanggalLahir = new DateOnly(1998, 9, 4),
            TanggalMulaiBekerja = new DateOnly(2022, 9, 1),
            BatasUsiaPensiun = new DateOnly(2056, 9, 4),
            IsActive = true
        };

        // Wire up atasan relationships
        segeraPensiun.AtasanLangsungId = direktur.Id;
        akanPensiun.AtasanLangsungId = kepala.Id;
        pelaksana1.AtasanLangsungId = kepala.Id;
        pelaksana2.AtasanLangsungId = kepala.Id;
        pelaksana3.AtasanLangsungId = direktur.Id;
        muda.AtasanLangsungId = direktur.Id;

        db.Employees.AddRange(
            direktur, kepala, analisUtama,
            segeraPensiun, akanPensiun,
            pelaksana1, pelaksana2, pelaksana3,
            purnatugas, muda
        );

        await db.SaveChangesAsync();
    }

    private static async Task SeedUsersAsync(AppDbContext db)
    {
        if (await db.AppUsers.AnyAsync()) return;

        // One dummy user per role — all use password "Password123"
        var hash = BCrypt.Net.BCrypt.HashPassword("Password123");

        db.AppUsers.AddRange(
            new AppUser
            {
                Id = Guid.Parse("22222222-0000-0000-0000-000000000001"),
                Username = "pegawai.hendra",
                PasswordHash = hash,
                Role = UserRole.Pegawai,
                EmployeeId = Guid.Parse("11111111-0000-0000-0000-000000000004") // Hendra
            },
            new AppUser
            {
                Id = Guid.Parse("22222222-0000-0000-0000-000000000002"),
                Username = "atasan.bambang",
                PasswordHash = hash,
                Role = UserRole.AtasanLangsung,
                EmployeeId = Guid.Parse("11111111-0000-0000-0000-000000000001") // Bambang (direktur)
            },
            new AppUser
            {
                Id = Guid.Parse("22222222-0000-0000-0000-000000000003"),
                Username = "upsdm.siti",
                PasswordHash = hash,
                Role = UserRole.UpSdm,
                EmployeeId = Guid.Parse("11111111-0000-0000-0000-000000000002") // Siti
            },
            new AppUser
            {
                Id = Guid.Parse("22222222-0000-0000-0000-000000000004"),
                Username = "pimpinan.unit",
                PasswordHash = hash,
                Role = UserRole.PimpinanUnitPengusul,
                EmployeeId = null
            },
            new AppUser
            {
                Id = Guid.Parse("22222222-0000-0000-0000-000000000005"),
                Username = "upsdm.pusat",
                PasswordHash = hash,
                Role = UserRole.UpSdmPusat,
                EmployeeId = null
            },
            new AppUser
            {
                Id = Guid.Parse("22222222-0000-0000-0000-000000000006"),
                Username = "ppk.admin",
                PasswordHash = hash,
                Role = UserRole.PybDanPpk,
                EmployeeId = null
            }
        );

        await db.SaveChangesAsync();
    }
}
