using FluentValidation;
using GovBridge.Application.CQRS.Services.Command.Request;

namespace GovBridge.Application.Validators.ServiceValidators;

public class CreateServiceCommandRequestValidator : AbstractValidator<CreateServiceCommandRequest>
{
    public CreateServiceCommandRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty().WithMessage("Xidmət adı boş ola bilməz.")
            .MaximumLength(100).WithMessage("Xidmət adı 100 simvoldan çox ola bilməz.");

        // Əgər Description (təsvir) varsa, onu da yoxlayaq
        RuleFor(request => request.Description)
            .NotEmpty().WithMessage("Xidmət təsviri mütləqdir.");
    }
}