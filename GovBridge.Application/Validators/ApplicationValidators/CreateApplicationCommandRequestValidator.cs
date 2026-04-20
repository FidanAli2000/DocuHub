using FluentValidation;
using GovBridge.Application.CQRS.Applications.Command.Request;

namespace GovBridge.Application.Validators.ApplicationValidators;

public class CreateApplicationCommandRequestValidator : AbstractValidator<CreateApplicationCommandRequest>
{
    public CreateApplicationCommandRequestValidator()
    {
        // 1. EmployeeId mütləq olmalıdır
        RuleFor(x => x.EmployeeId)
            .NotEmpty().WithMessage("İşçi məlumatı boş ola bilməz.");

        // 2. CitizenId mütləq olmalıdır
        RuleFor(x => x.CitizenId)
            .NotEmpty().WithMessage("Vətəndaş məlumatı boş ola bilməz.");

        // 3. Müraciət nömrəsi boş qala bilməz
        RuleFor(x => x.ApplicationNumber)
            .NotEmpty().WithMessage("Müraciət nömrəsi qeyd edilməlidir.");

        // 4. Siyahı boş olmamalıdır (Ən az bir xidmət seçilməlidir)
        RuleFor(x => x.InvoiceItems)
            .NotEmpty().WithMessage("Ən azı bir xidmət seçilməlidir.");
    }
}