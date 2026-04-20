using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Users.Query.Response;
using MediatR;
using System.Collections.Generic;

namespace GovBridge.Application.CQRS.Operations.Query
{
    public class GetAllUsersQueryRequest : IRequest<ResponseModel<List<GetAllUsersQueryResponse>>>
    {
    }
}