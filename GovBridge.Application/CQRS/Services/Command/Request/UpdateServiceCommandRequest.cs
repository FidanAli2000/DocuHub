using MediatR;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Services.Command.Response;

namespace GovBridge.Application.CQRS.Services.Command.Request;

public class UpdateServiceCommandRequest : IRequest<ResponseModel<UpdateServiceCommandResponse>>
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}