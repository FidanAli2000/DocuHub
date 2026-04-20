namespace GovBridge.Application.CQRS.Operations.Command;

public class UpdateOperationStatusCommandResponse
{
    public int Id { get; set; }
    public string NewStatus { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsSuccess { get; set; }
}