using MediatR;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Services.Query.Response;

namespace GovBridge.Application.CQRS.Services.Query.Request;

public class GetByIdServiceQueryRequest : IRequest<ResponseModel<GetByIdServiceQueryResponse>>
{
    public int Id { get; set; }

    // Müəllimin yazdığı konstruktor:
    public GetByIdServiceQueryRequest(int id)
    {
        Id = id;
    }

    // Boş konstruktor (bəzi hallarda lazım olur)
    public GetByIdServiceQueryRequest() { }
}