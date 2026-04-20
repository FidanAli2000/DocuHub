using Common.GlobalExceptionsResponses.Generics;
using Domain.Extensions;
using GovBridge.Application.CQRS.Applications.Query.Request;
using GovBridge.Application.CQRS.Applications.Query.Response;
using GovBridge.Application.DTOs.InvoiceItemDtos;
using MediatR;
using Repository.Common;

namespace GovBridge.Application.CQRS.Applications.Handler.QueryHandlers;

public class GetAllApplicationQueryHandler : IRequestHandler<GetAllApplicationQueryRequest, ResponseModel<Pagination<GetAllApplicationQueryResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllApplicationQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<Pagination<GetAllApplicationQueryResponse>>> Handle(GetAllApplicationQueryRequest request, CancellationToken cancellationToken)
    {
        // 1. Repository-dən bütün müraciətləri çəkirik
        var query = _unitOfWork.ApplicationRepository.GetAll();

        // 2. Ümumi sayı tapırıq (Səhifələmə üçün)
        var totalCount = query.Count();

        // 3. Səhifələməni tətbiq edirik
        var pagedData = query.PageBy(request.Page, request.Limit).ToList();

        // 4. Mapping - Entity-dən Response-a çevirmə
        var list = pagedData.Select(app => new GetAllApplicationQueryResponse
        {
            Id = app.Id,
            EmployeeId = app.EmployeeId,
            CitizenId = app.CitizenId,
            ApplicationNumber = app.ApplicationNumber,
            ApplicationPriority = app.ApplicationPriority,

            // Details siyahısını DTO-ya çeviririk
            Details = app.Details != null
                ? app.Details.Select(d => new GetAllApplicationQueryResponseDetailDto
                {
                    Id = d.Id,
                    ServiceId = d.ServiceId,
                    Quantity = d.Quantity
                }).ToList()
                : new List<GetAllApplicationQueryResponseDetailDto>()
        }).ToList();

        // 5. Pagination obyektini yaradırıq
        var pagination = new Pagination<GetAllApplicationQueryResponse>(list, totalCount, request.Page, request.Limit);

        // 6. ResponseModel daxilində geri qaytarırıq
        return new ResponseModel<Pagination<GetAllApplicationQueryResponse>>(pagination);
    }
}