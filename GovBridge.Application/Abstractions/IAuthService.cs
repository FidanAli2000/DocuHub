using Common.GlobalExceptionsResponses;
using GovBridge.Application.DTOs;

namespace GovBridge.Application.Abstractions;

public interface IAuthService
{
    Task<ErrorResponse> ValidationEmail(ValidateEmailDto validateEmailDto);
    Task<ErrorResponse> ResetPassword(ResetPasswordDto request);
}