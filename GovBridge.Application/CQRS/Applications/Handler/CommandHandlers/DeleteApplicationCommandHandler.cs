using MediatR;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Applications.Command.Request;
using Repository.Common;

namespace GovBridge.Application.CQRS.Applications.Handler.CommandHandlers;

public class DeleteApplicationCommandHandler : IRequestHandler<DeleteApplicationCommandRequest, ResponseModel<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteApplicationCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<bool>> Handle(DeleteApplicationCommandRequest request, CancellationToken cancellationToken)
    {
        var application = await _unitOfWork.ApplicationRepository.GetByIdAsync(request.Id);

        if (application == null)
        {
            return new ResponseModel<bool> { Message = "Müraciət tapılmadı.", IsSuccess = false };
        }

        _unitOfWork.ApplicationRepository.Delete(application.Id);
        await _unitOfWork.SaveChangesAsync();

        return new ResponseModel<bool>(true);
    }
}