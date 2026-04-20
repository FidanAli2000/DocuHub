using MediatR;
using Common.GlobalExceptionsResponses.Generics;

namespace GovBridge.Application.CQRS.Services.Command.Request;

public class DeleteServiceCommandRequest : IRequest<ResponseModel<bool>>
{
    public int Id { get; set; }

    // Müəllimin yazdığı konstruktoru da bura əlavə edirik:
    public DeleteServiceCommandRequest(int id)
    {
        Id = id;
    }

    // Default konstruktor (bəzi hallarda lazım olur)
    public DeleteServiceCommandRequest() { }
}