using MediatR;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Applications.Command.Response;
using System.Collections.Generic;

namespace GovBridge.Application.CQRS.Applications.Command.Request;

public class CreateApplicationCommandRequest : IRequest<ResponseModel<CreateApplicationCommandResponse>>
{
    public int EmployeeId { get; set; }
    public int CitizenId { get; set; }
    public string ApplicationNumber { get; set; } = null!;

    // Bax, bu siyahı Handler-dəki 32-ci sətiri yaşıl edir
    public List<CreateInvoiceItemDto> InvoiceItems { get; set; } = new();
}

// BU KLASIN ADINA VƏ İÇİNDƏKİ SAHƏLƏRƏ DİQQƏT:
public class CreateInvoiceItemDto // Adını dəyişdik
{
    public int ServiceId { get; set; }
    public int Quantity { get; set; }
}