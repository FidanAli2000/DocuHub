using MediatR;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Services.Query.Response;

namespace GovBridge.Application.CQRS.Services.Query.Request;

public class GetAllServiceQueryRequest : IRequest<Pagination<GetAllServiceQueryResponse>>
{
    public int Limit { get; set; } = 15;
    public int Page { get; set; } = 1;
}