using Common.GlobalExceptionsResponses.Generics;
using MediatR;

namespace GovBridge.Application.CQRS.Operations.Command;

public class UpdateOperationStatusCommandRequest : IRequest<ResponseModel<UpdateOperationStatusCommandResponse>>
{
    public int Id { get; set; }
    public string Status { get; set; } // Məsələn: "HAZIRDIR", "RƏDD EDİLDİ"
}