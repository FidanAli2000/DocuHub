using GovBridge.Application.CQRS.Applications.Command.Response;
using GovBridge.Application.DTOs;
using MediatR;

namespace GovBridge.Application.CQRS.Applications.Command.Request;

// Sənin proyektində Response faylı da var deyə, bunu IRequest<CreatePassportApplicationCommandResponse> edirik
public class CreatePassportApplicationCommandRequest : IRequest<CreatePassportApplicationCommandResponse>
{
    public PassportApplicationDto PassportData { get; set; }

    public CreatePassportApplicationCommandRequest(PassportApplicationDto passportData)
    {
        PassportData = passportData;
    }
}