namespace GovBridge.Application.CQRS.Operations.Query;

public class GetUserSpecificOperationsQueryResponse
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Status { get; set; }
    public string CreatedAt { get; set; }

    // 🛡️ Dövlət işi detalları:
    public string ReferenceNumber { get; set; } // Məsələn: GB-2026-X99
    public string Description { get; set; }    // Sənədin qısa izahı
    public bool IsUrgent { get; set; }         // Təcililik statusu
}