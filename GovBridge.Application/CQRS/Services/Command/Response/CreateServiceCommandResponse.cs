namespace GovBridge.Application.CQRS.Services.Command.Response;

public class CreateServiceCommandResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}