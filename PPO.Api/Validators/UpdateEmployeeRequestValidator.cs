using FluentValidation;
using PPO.Core.DTOs;

namespace PPO.Api.Validators;

public class UpdateEmployeeRequestValidator : AbstractValidator<UpdateEmployeeRequest>
{
    public UpdateEmployeeRequestValidator()
    {
        RuleFor(x => x.Nama).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.UnitKerja).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Jabatan).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Golongan).NotEmpty().MaximumLength(10);
        RuleFor(x => x.BupUmur).InclusiveBetween(56, 70);
    }
}
