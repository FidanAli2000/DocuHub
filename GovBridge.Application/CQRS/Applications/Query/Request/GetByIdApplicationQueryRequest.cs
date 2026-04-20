using GovBridge.Application.CQRS.Applications.Query.Response;
using Common.GlobalExceptionsResponses.Generics;
using MediatR;

namespace GovBridge.Application.CQRS.Applications.Query.Request;

public class GetByIdApplicationQueryRequest : IRequest<ResponseModel<GetByIdApplicationQueryResponse>>
{
    // Bax, bu sətir çatışmır deyə Controller-də xəta verirdi:
    public int Id { get; set; }

    // Boş konstruktor (Controller-dəki obyekt yaradılması üçün)
    public GetByIdApplicationQueryRequest() { }

    // Opsional: Konstruktorla göndərmək istəsən
    public GetByIdApplicationQueryRequest(int id)
    {
        Id = id;
    }
}