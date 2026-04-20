using MediatR;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Applications.Command.Response; // Bu sətir vacibdir!
using System.Collections.Generic;

namespace GovBridge.Application.CQRS.Applications.Command.Request;

public class CreateRefundApplicationCommandRequest : IRequest<ResponseModel<CreateRefundApplicationCommandResponse>>
{
    public int EmployeeId { get; set; }
    public int CitizenId { get; set; }
    public string ApplicationNumber { get; set; } = null!;
    public int SellApplicationId { get; set; }

    // Artıq bu RefundItemDto-nu Response-dan götürəcək:
    public List<RefundItemDto> InvoiceItems { get; set; } = new();
}