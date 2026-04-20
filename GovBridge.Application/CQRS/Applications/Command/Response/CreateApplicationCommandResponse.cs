using GovBridge.Application.DTOs.InvoiceItemDtos; // 🎯 BURAYA DİQQƏT

namespace GovBridge.Application.CQRS.Applications.Command.Response;

public class CreateApplicationCommandResponse
{
    public int Id { get; set; }
    public string ApplicationNumber { get; set; } = null!;
    public int CitizenId { get; set; }

    // 🎯 Bax, buradakı tip Handler-dəki "new" etdiyinlə 100% eyni olmalıdır:
    public List<InvoiceItemRequestDto> InvoiceItems { get; set; } = new();
}