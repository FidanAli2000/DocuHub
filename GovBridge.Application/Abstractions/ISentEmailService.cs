using Common.GlobalExceptionsResponses;
using GovBridge.Application.DTOs;

namespace GovBridge.Application.Abstractions;

public interface ISentEmailService
{
    Task<ErrorResponse> SendEmailForForgetPassword(ForgetPasswordDto forgetPasswordDto);
    Task<ErrorResponse> SendEmailForUpdateProfile(int userId);
    Task<ErrorResponse> SendEmailForRegistration(string email);
}