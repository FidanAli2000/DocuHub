namespace GovBridge.Application.CQRS.Operations.Query;

public class GetAllOperationsQueryResponse
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Status { get; set; }
    public string CreatedAt { get; set; }
    public string UserFullName { get; set; }
}