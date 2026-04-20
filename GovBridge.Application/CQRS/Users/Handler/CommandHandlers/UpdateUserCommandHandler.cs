using MediatR;
using Repository.Common;
using GovBridge.Application.CQRS.Users.Command.Request;

namespace GovBridge.Application.CQRS.Users.Handler.CommandHandlers;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommandRequest>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateUserCommandRequest request, CancellationToken cancellationToken)
    {
        // 1. Mövcud istifadəçini ID-yə görə bazadan tapırıq
        var currentUser = await _unitOfWork.UserRepository.GetByIdAsync(request.Id);

        // 2. Yeni məlumatları Request-dən alıb mənimsədirik
        currentUser.Name = request.Name;
        currentUser.Surname = request.Surname;
        currentUser.Email = request.Email;

        // 3. Repository üzərindən yeniləmə əmrini veririk
        _unitOfWork.UserRepository.Update(currentUser);

        // 4. Dəyişiklikləri bazada yadda saxlayırıq
        await _unitOfWork.SaveChangesAsync();
    }
}