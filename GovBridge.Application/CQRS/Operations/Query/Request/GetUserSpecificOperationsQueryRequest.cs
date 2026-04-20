using Common.GlobalExceptionsResponses.Generics;
using MediatR;

namespace GovBridge.Application.CQRS.Operations.Query;

public class GetUserSpecificOperationsQueryRequest : IRequest<ResponseModel<List<GetUserSpecificOperationsQueryResponse>>>
{
}