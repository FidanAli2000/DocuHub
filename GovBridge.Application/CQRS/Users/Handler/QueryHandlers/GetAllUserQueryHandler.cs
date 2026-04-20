using MediatR;
using Repository.Common;
using Domain.Extensions;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Users.Query.Request;
using GovBridge.Application.CQRS.Users.Query.Response;

namespace GovBridge.Application.CQRS.Users.Handler.QueryHandlers;

public class GetAllUserQueryHandler : IRequestHandler<GetAllUserQueryRequest, Pagination<GetAllUserQueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllUserQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Pagination<GetAllUserQueryResponse>> Handle(GetAllUserQueryRequest request, CancellationToken cancellationToken)
    {
        // 1. Bazadan bütün istifadəçiləri IQueryable olaraq götürürük
        var users = _unitOfWork.UserRepository.GetAll();

        // 2. Ümumi sayı hesablayırıq
        var totalCount = users.Count();

        // 3. Səhifələmə (Pagination) tətbiq edirik
        users = users.PageBy(request.Page, request.Limit);

        // 4. Entity-ləri Response (DTO) modelinə çeviririk (Mapping)
        var list = users.Select(u => new GetAllUserQueryResponse
        {
            Id = u.Id,
            Name = u.Name,
            Surname = u.Surname,
            Email = u.Email,
            UserType = u.UserType
        }).ToList();

        // 5. Nəticəni Pagination modeli daxilində geri qaytarırıq
        return new Pagination<GetAllUserQueryResponse>(list, totalCount, request.Page, request.Limit);
    }
}