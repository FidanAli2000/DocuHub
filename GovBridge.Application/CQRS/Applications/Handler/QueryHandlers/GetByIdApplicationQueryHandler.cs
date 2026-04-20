using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Applications.Query.Request;
using GovBridge.Application.CQRS.Applications.Query.Response;
using MediatR;
using Repository.Common;

namespace GovBridge.Application.CQRS.Applications.Handler.QueryHandlers;

public class GetByIdApplicationQueryHandler : IRequestHandler<GetByIdApplicationQueryRequest, ResponseModel<GetByIdApplicationQueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetByIdApplicationQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<GetByIdApplicationQueryResponse>> Handle(GetByIdApplicationQueryRequest request, CancellationToken cancellationToken)
    {
        // 1. Müraciəti bazadan tapırıq
        var app = await _unitOfWork.ApplicationRepository.GetByIdAsync(request.Id);

        // 2. Əgər müraciət tapılmasa, xəta qaytarırıq
        if (app == null)
        {
            return new ResponseModel<GetByIdApplicationQueryResponse>
            {
                Message = "Müraciət tapılmadı.",
                IsSuccess = false
            };
        }

        // 3. Tapılan məlumatı Response modelinə Map edirik (Sənin adlarına uyğun)
        var response = new GetByIdApplicationQueryResponse
        {
            Id = app.Id,
            EmployeeId = app.EmployeeId,
            CitizenId = app.CitizenId,
            ApplicationNumber = app.ApplicationNumber,
            ApplicationPriority = app.ApplicationPriority,

            // Detalları (ApplicationDetail) siyahı halında doldururuq
            Details = app.Details != null ? app.Details.Select(d => new global::Domain.Entities.ApplicationDetail
            {
                Id = d.Id,
                ServiceId = d.ServiceId,
                Quantity = d.Quantity,
                ApplicationId = app.Id
            }).ToList() : new List<global::Domain.Entities.ApplicationDetail>()
        };

        // 4. Uğurlu nəticəni qaytarırıq
        return new ResponseModel<GetByIdApplicationQueryResponse>(response);
    }
}