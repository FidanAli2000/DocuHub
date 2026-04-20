using MediatR;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Applications.Command.Response;
using System.Collections.Generic;

namespace GovBridge.Application.CQRS.Applications.Command.Request;

public class UpdateApplicationCommandRequest : IRequest<ResponseModel<UpdateApplicationCommandResponse>>
{
    public int Id { get; set; } // Validator-dakı 11-ci sətir üçün
    public string Content { get; set; } = null!; // Validator-dakı 15-ci sətir üçün
    public string DocumentUrl { get; set; } = null!; // Validator-dakı 20-ci sətir üçün

    public int EmployeeId { get; set; }
    public int CitizenId { get; set; }
    public string ApplicationNumber { get; set; } = null!;

    public List<UpdateInvoiceItemDto> InvoiceItems { get; set; } = new();
}

public class UpdateInvoiceItemDto
{
    public int ServiceId { get; set; }
    public int Quantity { get; set; }
}