using FluentValidation;
using GovBridge.Application.CQRS.Applications.Command.Request;
using Repository.Common;

namespace GovBridge.Application.Validators.Applications;

public class RefundRequestValidator : AbstractValidator<CreateRefundApplicationCommandRequest>
{
    private readonly IUnitOfWork _unitOfWork;

    public RefundRequestValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        // 1. Əsas müraciət ID-si boş ola bilməz
        RuleFor(x => x.SellApplicationId)
            .NotEmpty().WithMessage("Orijinal müraciət nömrəsi (SellApplicationId) boş ola bilməz.");

        // 2. Vətəndaş məlumatı mütləq olmalıdır
        RuleFor(x => x.CitizenId)
            .NotEmpty().WithMessage("Vətəndaş məlumatı daxil edilməlidir.");

        // 🔥 XƏTANIN HƏLLİ: ServiceId birbaşa request-də deyil, siyahıdadır.
        // Əvvəlcə siyahının boş olmadığını yoxlayırıq:
        RuleFor(x => x.InvoiceItems)
            .NotEmpty().WithMessage("Ən azı bir xidmət seçilməlidir.")
            .Must(list => list != null && list.Count > 0).WithMessage("Qaytarılacaq xidmət siyahısı boş ola bilməz.");

        // Siyahının İÇİNDƏKİ hər bir element üçün ServiceId-ni yoxlayırıq:
        RuleForEach(x => x.InvoiceItems).ChildRules(item =>
        {
            item.RuleFor(i => i.ServiceId)
                .GreaterThan(0).WithMessage("Xidmət nömrəsi düzgün qeyd edilməlidir.");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("Miqdar 0-dan böyük olmalıdır.");
        });

        // 3. Bazada belə bir orijinal müraciətin olub-olmadığını yoxlayırıq (Async)
        RuleFor(request => request.SellApplicationId)
            .MustAsync(async (sellId, token) =>
            {
                var sellApp = await _unitOfWork.ApplicationRepository.GetByIdAsync(sellId);
                return sellApp != null;
            })
            .WithMessage("Göstərilən nömrəli orijinal müraciət sistemdə tapılmadı.");
    }
}