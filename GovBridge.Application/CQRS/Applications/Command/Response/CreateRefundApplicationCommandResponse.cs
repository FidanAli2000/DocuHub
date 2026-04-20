using System.Collections.Generic;

namespace GovBridge.Application.CQRS.Applications.Command.Response;

public class CreateRefundApplicationCommandResponse
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int CitizenId { get; set; }
    public string ApplicationNumber { get; set; } = null!;
    public int SellApplicationId { get; set; }
    public List<RefundItemDto> InvoiceItems { get; set; } = new();
}

// BAX PATRON, BU KLAS BURADA OLMALIDIR:
public class RefundItemDto
{
    public int ServiceId { get; set; }
    public int Quantity { get; set; }
}