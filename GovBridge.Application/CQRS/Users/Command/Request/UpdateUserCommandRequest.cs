using MediatR;

namespace GovBridge.Application.CQRS.Users.Command.Request;

public class UpdateUserCommandRequest : IRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string Email { get; set; } = null!;
}