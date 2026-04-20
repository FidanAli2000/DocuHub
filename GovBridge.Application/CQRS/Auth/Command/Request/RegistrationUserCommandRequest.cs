using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Auth.Command.Response;
using MediatR;

namespace GovBridge.Application.CQRS.Auth.Command.Request;

public class RegistrationUserCommandRequest : IRequest<ResponseModel<RegistrationUserCommandResponse>>
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string OtpCode { get; set; }
    // 🔥 Patron, FİN Kod bura mütləq əlavə olunmalıdır
    public string FinCode { get; set; }
}