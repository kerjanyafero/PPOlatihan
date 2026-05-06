using FluentValidation;
using PPO.Core.DTOs;

namespace PPO.Api.Validators;

public class CreateEmployeeRequestValidator : AbstractValidator<CreateEmployeeRequest>
{
    public CreateEmployeeRequestValidator()
    {
        RuleFor(x => x.Nip)
            .NotEmpty()
            .Length(18).WithMessage("NIP harus 18 digit.")
            .Matches(@"^\d{18}$").WithMessage("NIP harus berupa 18 angka.");

        RuleFor(x => x.Nama).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.UnitKerja).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Jabatan).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Golongan).NotEmpty().MaximumLength(10);

        RuleFor(x => x.TanggalLahir)
            .LessThan(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Tanggal lahir tidak valid.");

        RuleFor(x => x.TanggalMulaiBekerja)
            .LessThan(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Tanggal mulai bekerja tidak valid.")
            .GreaterThan(x => x.TanggalLahir)
            .WithMessage("Tanggal mulai bekerja harus setelah tanggal lahir.");

        RuleFor(x => x.BupUmur)
            .InclusiveBetween(56, 70).WithMessage("BUP harus antara 56–70 tahun.");
    }
}
