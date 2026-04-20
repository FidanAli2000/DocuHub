using Aplication.CQRS.Auth.Command.Request;
using GovBridge.Application.Abstractions;
using GovBridge.Application.CQRS.Auth.Command.Request;
using GovBridge.Application.DTOs;
using Microsoft.AspNetCore.Authorization; // 👈 Bu mütləq olmalıdır
using Microsoft.AspNetCore.Mvc;

namespace GovBridge.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "v1")]
    public class AuthController : BaseController
    {
        private readonly IAuthService _authService;
        private readonly ISentEmailService _sentEmailService;

        public AuthController(IAuthService authService, ISentEmailService sentEmailService)
        {
            _authService = authService;
            _sentEmailService = sentEmailService;
        }

        // 🔓 GİRİŞ: Hamı üçün açıq olmalıdır!
        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginUserCommandRequest userLogin)
            => Ok(await Sender.Send(userLogin));

        // 🔓 QEYDİYYAT: Yeni istifadəçi tokeni olmadan qeydiyyatdan keçir.
        [HttpPost("Register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegistrationUserCommandRequest request)
            => Ok(await Sender.Send(request));

        // 🔓 ŞİFRƏNİ UNUTMA: Tokeni olmayan istifadəçi üçün.
        [HttpPost("ForgetPassword/otp")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto forgetPasswordDto)
            => Ok(await _sentEmailService.SendEmailForForgetPassword(forgetPasswordDto));

        // 🔓 EMAİL TƏSDİQLƏMƏ: Qeydiyyat zamanı lazımdır.
        [HttpPost("ValidationEmail")]
        [AllowAnonymous]
        public async Task<IActionResult> ValidationEmail([FromBody] ValidateEmailDto validationDto)
            => Ok(await _authService.ValidationEmail(validationDto));

        // 🔓 QEYDİYYAT OTP GÖNDƏRMƏ: Token tələb etmir.
        [HttpPost("Register/Otp")]
        [AllowAnonymous]
        public async Task<IActionResult> SendRegisterOtp([FromBody] SendRegisterOtpDto request)
            => Ok(await _sentEmailService.SendEmailForRegistration(request.Email));

        // 🔓 ŞİFRƏNİ SIFIRLAMA: OTP-dən sonra şifrəni dəyişmək üçün.
        [HttpPost("ResetPassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto request)
            => Ok(await _authService.ResetPassword(request));
    }
}