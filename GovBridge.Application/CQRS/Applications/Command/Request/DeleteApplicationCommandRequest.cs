using MediatR;
using Common.GlobalExceptionsResponses.Generics;

namespace GovBridge.Application.CQRS.Applications.Command.Request;

public class DeleteApplicationCommandRequest : IRequest<ResponseModel<bool>>
{
    public int Id { get; set; }
}