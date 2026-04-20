using MediatR;
using Repository.Common;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Services.Query.Request;
using GovBridge.Application.CQRS.Services.Query.Response;

namespace GovBridge.Application.CQRS.Services.Handler.QueryHandlers;

public class GetByIdServiceQueryHandler : IRequestHandler<GetByIdServiceQueryRequest, ResponseModel<GetByIdServiceQueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetByIdServiceQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<GetByIdServiceQueryResponse>> Handle(GetByIdServiceQueryRequest request, CancellationToken cancellationToken)
    {
        // 1. Bazadan ID-yə görə xidməti tapırıq
        var currentService = await _unitOfWork.ServiceRepository.GetByIdAsync(request.Id);

        // 2. Entity-ni Response (DTO) modelinə çeviririk (Mapping)
        var mappedService = new GetByIdServiceQueryResponse
        {
            Id = currentService.Id,
            Name = currentService.Name
        };

        // 3. ResponseModel daxilində geri qaytarırıq
        return new ResponseModel<GetByIdServiceQueryResponse>(mappedService);
    }
}