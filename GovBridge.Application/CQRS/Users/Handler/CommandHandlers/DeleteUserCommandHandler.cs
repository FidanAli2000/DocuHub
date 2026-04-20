using MediatR;
using Repository.Common;
using GovBridge.Application.CQRS.Users.Command.Request;

namespace GovBridge.Application.CQRS.Users.Handler.CommandHandlers;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommandRequest>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUserCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteUserCommandRequest request, CancellationToken cancellationToken)
    {
        // 1. Repository üzərindən Id-yə görə silmə əmrini veririk
        _unitOfWork.UserRepository.Delete(request.Id);

        // 2. Dəyişiklikləri bazada yadda saxlayırıq
        await _unitOfWork.SaveChangesAsync();
    }
}