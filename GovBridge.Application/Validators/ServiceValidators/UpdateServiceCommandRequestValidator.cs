using FluentValidation;
using GovBridge.Application.CQRS.Services.Command.Request;

namespace GovBridge.Application.Validators.ServiceValidators;

public class UpdateServiceCommandRequestValidator : AbstractValidator<UpdateServiceCommandRequest>
{
    public UpdateServiceCommandRequestValidator()
    {
        RuleFor(request => request.Id)
            .NotEmpty().WithMessage("Yenilənəcək xidmətin ID-si mütləqdir.");

        RuleFor(request => request.Name)
            .NotEmpty().WithMessage("Xidmət adı boş ola bilməz.")
            .MaximumLength(100);
    }
}