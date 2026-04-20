using GovBridge.Application.DTOs.InvoiceItemDtos; // 👈 Bunu əlavə et

namespace GovBridge.Application.CQRS.Applications.Query.Response;

public class GetAllApplicationQueryResponse
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int CitizenId { get; set; }
    public string ApplicationNumber { get; set; }
    public InvoiceType ApplicationPriority { get; set; }

    // 🎯 Entity yerinə DTO istifadə edirik:
    public List<GetAllApplicationQueryResponseDetailDto> Details { get; set; }
}