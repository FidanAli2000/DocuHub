using FluentValidation;
using GovBridge.Application.CQRS.Users.Command.Request;

namespace GovBridge.Application.Validators.UserValidators;

public class UpdateUserCommandRequestValidator : AbstractValidator<UpdateUserCommandRequest>
{
    public UpdateUserCommandRequestValidator()
    {
        // Name yoxlanışı
        RuleFor(request => request.Name)
            .NotEmpty().WithMessage("Ad boş ola bilməz.")
            .MaximumLength(50).WithMessage("Ad 50 simvoldan çox ola bilməz.")
            .MinimumLength(2).WithMessage("Ad ən az 2 simvol olmalıdır.");

        // Surname yoxlanışı
        RuleFor(request => request.Surname)
            .NotEmpty().WithMessage("Soyad boş ola bilməz.")
            .MaximumLength(50).WithMessage("Soyad 50 simvoldan çox ola bilməz.")
            .MinimumLength(2).WithMessage("Soyad ən az 2 simvol olmalıdır.");

        // Email yoxlanışı
        RuleFor(request => request.Email)
            .NotEmpty().WithMessage("Email boş ola bilməz.")
            .EmailAddress().WithMessage("Email formatı düzgün deyil.")
            .MaximumLength(50);
    }
}