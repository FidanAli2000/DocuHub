using Domain.Entities;
using GovBridge.Domain.Entities;

namespace GovBridge.Application.CQRS.Applications.Query.Response;

public class GetByIdApplicationQueryResponse
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int CitizenId { get; set; }
    public string ApplicationNumber { get; set; }
    public InvoiceType ApplicationPriority { get; set; }
    public List<ApplicationDetail> Details { get; set; }
}