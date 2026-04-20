using Common.Exceptions;
using Common.GlobalExceptionsResponses;
using Domain.Extensions;
using GovBridge.Application.Abstractions;
using GovBridge.Application.DTOs;
using Microsoft.Extensions.Configuration;
using Repository.Common;

namespace GovBridge.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;

    public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    // 1. Şifrənin yenilənməsi (OTP kodu ilə) - Professional Düzəliş
    public async Task<ErrorResponse> ResetPassword(ResetPasswordDto request)
    {
        // 🎯 Addım 1: OTP kodunu bazadan tapırıq
        var otp = await _unitOfWork.SentEmailRepository.GetAsync(request.OtpCode);

        if (otp == null)
            throw new BadRequestException("OTP kodu yanlışdır və ya tapılmadı.");

        // 🎯 Addım 2: Təhlükəsizlik yoxlaması - Email uyğunluğu (ToLower və Trim mütləqdir!)
        // Bazadakı email ilə gələn email-i təmizləyib müqayisə edirik
        if (otp.Email.ToLower().Trim() != request.Email.ToLower().Trim())
            throw new BadRequestException("Bu OTP kod daxil etdiyiniz email ünvanına aid deyil.");

        // 🎯 Addım 3: Vaxt və İstifadə yoxlaması
        if (DateTime.Now - otp.CreatedDate > TimeSpan.FromMinutes(15))
            throw new BadRequestException("Kodun vaxtı bitib (15 dəqiqə keçib).");

        if (otp.IsUsed)
            throw new BadRequestException("Bu kod artıq istifadə olunub.");

        // 🎯 Addım 4: İstifadəçini tapırıq
        var user = await _unitOfWork.UserRepository.GetUserByEmailAsync(request.Email.Trim());

        if (user == null)
            throw new BadRequestException("Sistemdə bu email ilə istifadəçi tapılmadı.");

        // 🎯 Addım 5: Şifrəni yeniləyirik
        user.PasswordHash = PasswordHasher.ComputeStringToSha256Hash(request.NewPassword);
        otp.IsUsed = true; // Kodu "işlənmiş" edirik

        await _unitOfWork.SaveChangesAsync();

        return new ErrorResponse(); // Uğurlu cavab
    }

    // 2. Email təsdiqləmə məntiqi (Validation)
    public async Task<ErrorResponse> ValidationEmail(ValidateEmailDto validateEmailDto)
    {
        var emailRecord = await _unitOfWork.SentEmailRepository.GetAsync(validateEmailDto.SecurityKey);

        if (emailRecord == null)
            throw new BadRequestException("Təsdiqləmə açarı tapılmadı.");

        // Email müqayisəsində boşluqları və registri nəzərə alırıq
        if (emailRecord.Email.ToLower().Trim() != validateEmailDto.Email.ToLower().Trim())
            throw new BadRequestException("Email ünvanı açar ilə uyğun gəlmir.");

        if (DateTime.Now - emailRecord.CreatedDate > TimeSpan.FromMinutes(15))
            throw new BadRequestException("Təsdiqləmə müddəti bitib.");

        if (emailRecord.IsUsed)
            throw new BadRequestException("Bu link və ya kod artıq istifadə edilib.");

        return new ErrorResponse();
    }
}