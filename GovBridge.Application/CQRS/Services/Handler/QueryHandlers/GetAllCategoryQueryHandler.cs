using MediatR;
using Repository.Common;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Services.Query.Request;
using GovBridge.Application.CQRS.Services.Query.Response;

namespace GovBridge.Application.CQRS.Services.Handler.QueryHandlers;

public class GetAllServiceQueryHandler : IRequestHandler<GetAllServiceQueryRequest, Pagination<GetAllServiceQueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllServiceQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Pagination<GetAllServiceQueryResponse>> Handle(GetAllServiceQueryRequest request, CancellationToken cancellationToken)
    {
        // 1. Bazadan bütün xidmətləri IQueryable olaraq alırıq
        var services = _unitOfWork.ServiceRepository.GetAll();

        // 2. Ümumi sayı tapırıq (Pagination üçün lazımdır)
        var totalCount = services.Count();

        // 3. Səhifələməni tətbiq edirik (Domain.Extensions-dakı PageBy metodun varsa)
        services = services.Skip((request.Page - 1) * request.Limit).Take(request.Limit);
        // 4. Bazadan gələn Entity-ləri Response (DTO) modellərinə çeviririk (Müəllimin 33-cü sətri)
        var list = services.Select(s => new GetAllServiceQueryResponse
        {
            Id = s.Id,
            Name = s.Name
        }).ToList();

        // 5. Pagination obyekti olaraq geri qaytarırıq
        return new Pagination<GetAllServiceQueryResponse>(list, totalCount, request.Page, request.Limit);
    }
}