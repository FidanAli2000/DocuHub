using MediatR;

namespace GovBridge.Application.CQRS.Users.Command.Request;

public record DeleteUserCommandRequest(int Id) : IRequest;