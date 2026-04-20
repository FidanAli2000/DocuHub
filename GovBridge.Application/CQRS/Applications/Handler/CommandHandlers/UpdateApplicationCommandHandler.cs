using MediatR;
using System.Linq;
using System.Collections.Generic;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Applications.Command.Request;
using GovBridge.Application.CQRS.Applications.Command.Response;
using Repository.Common;

namespace GovBridge.Application.CQRS.Applications.Handler.CommandHandlers;

public class UpdateApplicationCommandHandler : IRequestHandler<UpdateApplicationCommandRequest, ResponseModel<UpdateApplicationCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateApplicationCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<UpdateApplicationCommandResponse>> Handle(UpdateApplicationCommandRequest request, CancellationToken cancellationToken)
    {
        // 1. Mövcud müraciəti tapırıq
        var currentApp = await _unitOfWork.ApplicationRepository.GetByIdAsync(request.Id);

        if (currentApp == null)
        {
            return new ResponseModel<UpdateApplicationCommandResponse> { Message = "Müraciət tapılmadı.", IsSuccess = false };
        }

        // 2. Əsas sahələri yeniləyirik
        currentApp.EmployeeId = request.EmployeeId;
        currentApp.CitizenId = request.CitizenId;
        currentApp.ApplicationNumber = request.ApplicationNumber;

        // 3. Detalları yeniləyirik
        // Artıq Details ICollection olduğu üçün Clear() və Add() 100% işləyəcək!
        if (currentApp.Details == null)
        {
            currentApp.Details = new List<global::Domain.Entities.ApplicationDetail>();
        }
        else
        {
            currentApp.Details.Clear();
        }

        // Yeni detalları hazırlayırıq
        var newDetails = request.InvoiceItems.Select(item => new global::Domain.Entities.ApplicationDetail
        {
            ServiceId = item.ServiceId,
            Quantity = (int)item.Quantity,
            ApplicationId = currentApp.Id
        }).ToList();

        // Tək-tək əlavə edirik (Entity Framework üçün ən sağlam yol budur)
        foreach (var detail in newDetails)
        {
            currentApp.Details.Add(detail);
        }

        // 4. Update və Save
        _unitOfWork.ApplicationRepository.Update(currentApp);
        await _unitOfWork.SaveChangesAsync();

        // 5. Response hazırlayırıq
        var response = new UpdateApplicationCommandResponse
        {
            Id = currentApp.Id,
            ApplicationNumber = currentApp.ApplicationNumber
        };

        return new ResponseModel<UpdateApplicationCommandResponse>(response);
    }
}