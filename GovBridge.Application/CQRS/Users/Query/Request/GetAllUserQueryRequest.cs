using MediatR;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Users.Query.Response;

namespace GovBridge.Application.CQRS.Users.Query.Request;

public class GetAllUserQueryRequest : IRequest<Pagination<GetAllUserQueryResponse>>
{
    public int Limit { get; set; } = 15;
    public int Page { get; set; } = 1;
}