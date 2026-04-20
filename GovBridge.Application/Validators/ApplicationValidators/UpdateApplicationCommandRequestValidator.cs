using FluentValidation;
using GovBridge.Application.CQRS.Applications.Command.Request;

namespace GovBridge.Application.Validators.ApplicationValidators;

public class UpdateApplicationCommandRequestValidator : AbstractValidator<UpdateApplicationCommandRequest>
{
    public UpdateApplicationCommandRequestValidator()
    {
        // 1. Yenilənəcək müraciətin ID-si mütləq gəlməlidir! (Create-dən fərqi budur)
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Yenilənəcək müraciət tapılmadı.");

        // 2. Müraciət mətni yenə də boş qala bilməz
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Müraciət mətni boş ola bilməz.")
            .MinimumLength(10).WithMessage("Müraciət mətni ən az 10 simvol olmalıdır.");

        // 3. Sənəd linki yenə də mütləqdir
        RuleFor(x => x.DocumentUrl)
            .NotEmpty().WithMessage("Zəruri sənədlər yüklənilməlidir.");
    }
}