using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Applications.Command.Request;
using GovBridge.Application.CQRS.Applications.Command.Response;
using MediatR;
using Repository.Common;

namespace GovBridge.Application.CQRS.Applications.Handler.CommandHandlers;

public class CreateRefundApplicationCommandHandler : IRequestHandler<CreateRefundApplicationCommandRequest, ResponseModel<CreateRefundApplicationCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateRefundApplicationCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<CreateRefundApplicationCommandResponse>> Handle(CreateRefundApplicationCommandRequest request, CancellationToken cancellationToken)
    {
        var currentApp = await _unitOfWork.ApplicationRepository.GetByIdAsync(request.SellApplicationId);

        if (currentApp == null)
        {
            return new ResponseModel<CreateRefundApplicationCommandResponse> { Message = "Orijinal müraciət tapılmadı.", IsSuccess = false };
        }

        var newRefundApp = new global::Application
        {
            EmployeeId = request.EmployeeId,
            CitizenId = request.CitizenId,
            ApplicationNumber = request.ApplicationNumber,
            ApplicationPriority = global::InvoiceType.Refund,
            SellApplicationId = request.SellApplicationId,
            Details = request.InvoiceItems.Select(item => new global::Domain.Entities.ApplicationDetail
            {
                ServiceId = item.ServiceId,
                Quantity = item.Quantity
            }).ToList()
        };

        await _unitOfWork.ApplicationRepository.CreateAsync(newRefundApp);
        await _unitOfWork.SaveChangesAsync();

        var response = new CreateRefundApplicationCommandResponse
        {
            Id = newRefundApp.Id,
            EmployeeId = newRefundApp.EmployeeId,
            CitizenId = newRefundApp.CitizenId,
            ApplicationNumber = newRefundApp.ApplicationNumber,
            SellApplicationId = newRefundApp.SellApplicationId ?? 0,
            InvoiceItems = new List<RefundItemDto>() // ADI DÜZƏLTDİK ✅
        };

        var items = newRefundApp.Details.Select(item => new RefundItemDto // ADI DÜZƏLTDİK ✅
        {
            ServiceId = item.ServiceId,
            Quantity = item.Quantity
        }).ToList();

        response.InvoiceItems.AddRange(items);

        return new ResponseModel<CreateRefundApplicationCommandResponse>(response);
    }
}