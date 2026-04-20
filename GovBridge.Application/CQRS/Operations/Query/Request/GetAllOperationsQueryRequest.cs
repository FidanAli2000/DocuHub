using Common.GlobalExceptionsResponses.Generics;
using MediatR;
using System.Collections.Generic;

namespace GovBridge.Application.CQRS.Operations.Query;

public class GetAllOperationsQueryRequest : IRequest<ResponseModel<List<GetAllOperationsQueryResponse>>>
{
    public string? Status { get; set; }
    public string? SearchTerm { get; set; }
}