namespace GovBridge.Application.CQRS.Services.Query.Response;

public class GetByIdServiceQueryResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}