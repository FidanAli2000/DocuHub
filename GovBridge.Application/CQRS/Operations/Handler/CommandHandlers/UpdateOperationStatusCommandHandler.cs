using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Operations.Command;
using MediatR;
using Repository.Common;

namespace GovBridge.Application.CQRS.Operations.Handler;

public class UpdateOperationStatusCommandHandler : IRequestHandler<UpdateOperationStatusCommandRequest, ResponseModel<UpdateOperationStatusCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOperationStatusCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<UpdateOperationStatusCommandResponse>> Handle(UpdateOperationStatusCommandRequest request, CancellationToken cancellationToken)
    {
        try
        {
            // 1. Müraciəti bazadan tapırıq
            var operation = await _unitOfWork.OperationRepository.GetByIdAsync(request.Id);

            if (operation == null)
            {
                return new ResponseModel<UpdateOperationStatusCommandResponse>("Müraciət tapılmadı!", false);
            }

            // 2. Statusu yeniləyirik (Dövlət portalı standartı: Həmişə BÖYÜK hərflə)
            operation.Status = request.Status.ToUpper();

            // 3. Repository-yə yenilənməni bildiririk
            _unitOfWork.OperationRepository.Update(operation);

            // 🚀 4. SQL-ə möhürü vururuq
            await _unitOfWork.SaveChangesAsync();

            // 5. Cavabı hazırlayırıq
            var result = new UpdateOperationStatusCommandResponse
            {
                Id = operation.Id,
                NewStatus = operation.Status,
                UpdatedAt = DateTime.Now,
                IsSuccess = true
            };

            return new ResponseModel<UpdateOperationStatusCommandResponse>(result);
        }
        catch (Exception ex)
        {
            return new ResponseModel<UpdateOperationStatusCommandResponse>($"Xəta baş verdi: {ex.Message}", false);
        }
    }
}