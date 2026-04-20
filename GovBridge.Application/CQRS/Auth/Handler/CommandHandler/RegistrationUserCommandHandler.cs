using Common.GlobalExceptionsResponses.Generics;
using Domain.Entities;
using Domain.Enums;
using Domain.Extensions;
using GovBridge.Application.CQRS.Auth.Command.Request;
using GovBridge.Application.CQRS.Auth.Command.Response;
using MediatR;
using Repository.Common;

namespace GovBridge.Application.CQRS.Auth.Handler.CommandHandler
{
    public class RegistrationUserCommandHandler : IRequestHandler<RegistrationUserCommandRequest, ResponseModel<RegistrationUserCommandResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RegistrationUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseModel<RegistrationUserCommandResponse>> Handle(RegistrationUserCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                // 1. OTP Kodunu yoxlayırıq
                var otp = await _unitOfWork.SentEmailRepository.GetAsync(request.OtpCode);

                if (otp == null)
                {
                    return new ResponseModel<RegistrationUserCommandResponse>("Təqdim olunan OTP kod yanlışdır!", false);
                }

                if (otp.IsUsed)
                {
                    return new ResponseModel<RegistrationUserCommandResponse>("Bu OTP kod artıq istifadə edilib!", false);
                }

                // 2. Email təkrarını yoxla (Security Check)
                var userByEmail = await _unitOfWork.UserRepository.GetUserByEmailAsync(request.Email);
                if (userByEmail != null)
                {
                    return new ResponseModel<RegistrationUserCommandResponse>("Bu email ünvanı ilə artıq qeydiyyat mövcuddur!", false);
                }

                // 🔥 3. FİN Kodun unikal olmasını yoxla (Dövlət Portalı Standartı)
                // Qeyd: GetByFinCodeAsync metodunu UserRepository-yə əlavə etməlisən
                var userByFin = await _unitOfWork.UserRepository.GetByFinCodeAsync(request.FinCode);
                if (userByFin != null)
                {
                    return new ResponseModel<RegistrationUserCommandResponse>("Bu FİN kod artıq başqa bir istifadəçiyə təhkim edilib!", false);
                }

                // 4. Şifrəni Hash edirik
                var hashedPassword = PasswordHasher.ComputeStringToSha256Hash(request.Password);

                // 5. Yeni User Entity-sini hazırlayırıq
                var newUser = new User
                {
                    Name = request.Name,
                    Surname = request.Surname,
                    Email = request.Email,
                    FinCode = request.FinCode.ToUpper(), // FİN həmişə böyük hərflə
                    PasswordHash = hashedPassword,
                    UserType = UserType.User, // Default olaraq vətəndaş kimi qeydiyyat
                    CreatedDate = DateTime.Now,
                    IsDeleted = false
                };

                // 6. Bazaya əlavə etmə prosesi (Repository üzərindən)
                await _unitOfWork.UserRepository.RegisterAsync(newUser);

                // 7. OTP-ni istifadə edilmiş kimi qeyd edirik
                otp.IsUsed = true;
                _unitOfWork.SentEmailRepository.Update(otp);

                // 🚀 8. Unit of Work vasitəsilə bütün dəyişiklikləri bir tranzaksiyada SQL-ə göndəririk
                await _unitOfWork.SaveChangesAsync();

                // 9. Uğurlu cavab modelini hazırlayırıq
                var responseData = new RegistrationUserCommandResponse
                {
                    Id = newUser.Id,
                    Name = newUser.Name,
                    Surname = newUser.Surname,
                    Email = newUser.Email,
                    FinCode = newUser.FinCode,
                    UserType = newUser.UserType
                };

                return new ResponseModel<RegistrationUserCommandResponse>(responseData);
            }
            catch (Exception ex)
            {
                // Hər hansı gözlənilməz xəta halında (SQL Timeout, Null reference və s.)
                return new ResponseModel<RegistrationUserCommandResponse>($"Sistem xətası baş verdi: {ex.Message}", false);
            }
        }
    }
}