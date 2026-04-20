namespace GovBridge.Application.CQRS.Applications.Command.Response;

public class UpdateApplicationCommandResponse
{
    public int Id { get; set; }
    public string ApplicationNumber { get; set; } = null!;
}