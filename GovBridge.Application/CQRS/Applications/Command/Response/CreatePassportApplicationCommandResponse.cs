namespace GovBridge.Application.CQRS.Applications.Command.Response;

public class CreatePassportApplicationCommandResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
    public string ApplicationNumber { get; set; }
}