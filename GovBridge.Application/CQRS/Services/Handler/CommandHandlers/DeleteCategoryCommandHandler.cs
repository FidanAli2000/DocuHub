using MediatR;
using Repository.Common;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Services.Command.Request;

namespace GovBridge.Application.CQRS.Services.Handler.CommandHandlers;

public class DeleteServiceCommandHandler : IRequestHandler<DeleteServiceCommandRequest, ResponseModel<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteServiceCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<bool>> Handle(DeleteServiceCommandRequest request, CancellationToken cancellationToken)
    {
        // 1. Repository vasitəsilə ID-yə görə silmə əmrini veririk
        _unitOfWork.ServiceRepository.Delete(request.Id);

        // 2. Dəyişiklikləri bazada yadda saxlayırıq
        await _unitOfWork.SaveChangesAsync();

        // 3. Əməliyyat uğurludursa true qaytarırıq
        return new ResponseModel<bool>(true);
    }
}