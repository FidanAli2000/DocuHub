using MediatR;
using Repository.Common;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Users.Query.Request;
using GovBridge.Application.CQRS.Users.Query.Response;

namespace GovBridge.Application.CQRS.Users.Handler.QueryHandlers;

public class GetByIdUserQueryHandler : IRequestHandler<GetByIdUserQueryRequest, ResponseModel<GetByIdUserQueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetByIdUserQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<GetByIdUserQueryResponse>> Handle(GetByIdUserQueryRequest request, CancellationToken cancellationToken)
    {
        // 1. Bazadan ID-yə görə istifadəçini tapırıq
        var currentUser = await _unitOfWork.UserRepository.GetByIdAsync(request.Id);

        // 2. Tapılan məlumatı Response (DTO) modelinə çeviririk (Mapping)
        var mappedUser = new GetByIdUserQueryResponse
        {
            Id = currentUser.Id,
            Name = currentUser.Name,
            Surname = currentUser.Surname,
            Email = currentUser.Email
        };

        // 3. Nəticəni ResponseModel daxilində geri qaytarırıq
        return new ResponseModel<GetByIdUserQueryResponse>(mappedUser);
    }
}