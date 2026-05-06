using FluentValidation;
using PPO.Core.DTOs;
using PPO.Core.Enums;

namespace PPO.Api.Validators;

public class CreateDismissalRequestValidator : AbstractValidator<CreateDismissalRequest>
{
    public CreateDismissalRequestValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.JenisPemberhentian).IsInEnum();
        RuleFor(x => x.AlasanPermohonan).MaximumLength(2000);
        RuleFor(x => x.TanggalEfektif)
            .GreaterThan(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Tanggal efektif harus di masa depan.")
            .When(x => x.TanggalEfektif.HasValue);
    }
}

public class ReviewDismissalRequestValidator : AbstractValidator<ReviewDismissalRequest>
{
    private static readonly string[] AllowedActions = ["Approved", "Rejected", "Verified", "Returned"];

    public ReviewDismissalRequestValidator()
    {
        RuleFor(x => x.Action)
            .NotEmpty()
            .Must(a => AllowedActions.Contains(a))
            .WithMessage($"Action harus salah satu dari: {string.Join(", ", AllowedActions)}.");
        RuleFor(x => x.Catatan).MaximumLength(2000);
    }
}
