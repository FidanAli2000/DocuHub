using MediatR;
using Repository.Common;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Services.Command.Request;
using GovBridge.Application.CQRS.Services.Command.Response;

namespace GovBridge.Application.CQRS.Services.Handler.CommandHandlers;

public class UpdateServiceCommandHandler : IRequestHandler<UpdateServiceCommandRequest, ResponseModel<UpdateServiceCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateServiceCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<UpdateServiceCommandResponse>> Handle(UpdateServiceCommandRequest request, CancellationToken cancellationToken)
    {
        // 1. Mövcud xidməti ID-yə görə bazadan tapırıq
        var currentService = await _unitOfWork.ServiceRepository.GetByIdAsync(request.Id);

        // 2. Yeni adı mənimsədirik
        currentService.Name = request.Name;

        // 3. Repository üzərindən yeniləmə əmrini veririk
        _unitOfWork.ServiceRepository.Update(currentService);

        // 4. Dəyişiklikləri bazada yadda saxlayırıq
        await _unitOfWork.SaveChangesAsync();

        // 5. Yenilənmiş məlumatı Response olaraq hazırlayırıq
        var response = new UpdateServiceCommandResponse
        {
            Id = currentService.Id,
            Name = currentService.Name
        };

        return new ResponseModel<UpdateServiceCommandResponse>(response);
    }
}