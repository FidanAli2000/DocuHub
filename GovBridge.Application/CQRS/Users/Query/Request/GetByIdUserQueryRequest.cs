using MediatR;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Users.Query.Response;

namespace GovBridge.Application.CQRS.Users.Query.Request;

public class GetByIdUserQueryRequest : IRequest<ResponseModel<GetByIdUserQueryResponse>>
{
    public GetByIdUserQueryRequest(int id)
    {
        Id = id;
    }

    public int Id { get; set; }
    // Qeyd: Müəllim şəkildə Name, Surname, Email-i də Request-ə qoyub, 
    // amma adətən GetById üçün sadəcə Id kifayətdir. 
    // Əgər qırmızı xəta verməsini istəmiriksə, onları da əlavə edək:
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? Email { get; set; }
}