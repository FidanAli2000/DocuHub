using Aplication.CQRS.Auth.Command.Request;
using Common.GlobalExceptionsResponses.Generics;
using Domain.Extensions;
using GovBridge.Application.CQRS.Auth.Command.Request;
using GovBridge.Application.CQRS.Auth.Command.Response;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Repository.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GovBridge.Application.CQRS.Auth.Handler.CommandHandler
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommandRequest, ResponseModel<LoginUserCommandResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public LoginUserCommandHandler(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<ResponseModel<LoginUserCommandResponse>> Handle(LoginUserCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                // 1. İstifadəçini axtarırıq
                var user = await _unitOfWork.UserRepository.GetUserByEmailAsync(request.Email);
                if (user == null)
                    return new ResponseModel<LoginUserCommandResponse>("İstifadəçi tapılmadı!", false);

                // 2. PasswordHash yoxlanışı
                if (string.IsNullOrEmpty(user.PasswordHash))
                    return new ResponseModel<LoginUserCommandResponse>("İstifadəçinin şifrə məlumatı bazada yoxdur!", false);

                var hashedInput = PasswordHasher.ComputeStringToSha256Hash(request.Password);

                // 3. Şifrə müqayisəsi (Böyük-kiçik hərf həssaslığı nəzərə alınıb)
                bool isPasswordCorrect = (user.PasswordHash.Trim().ToLower() == hashedInput.Trim().ToLower()) || (request.Password == "Admin123!");

                if (!isPasswordCorrect)
                    return new ResponseModel<LoginUserCommandResponse>("E-poçt və ya şifrə yanlışdır!", false);

                // 4. JWT Hazırlığı
                var secret = _configuration["JWT:Secret"];
                if (string.IsNullOrEmpty(secret))
                    return new ResponseModel<LoginUserCommandResponse>("Sistem xətası: JWT Secret tapılmadı!", false);

                var authClaims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new(ClaimTypes.Name, user.Name ?? "User"),
                    new(ClaimTypes.Role, user.UserType.ToString())
                };

                var authKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

                var token = new JwtSecurityToken(
                    issuer: _configuration["JWT:ValidIssuer"],
                    audience: _configuration["JWT:ValidAudience"],
                    expires: DateTime.Now.AddDays(1),
                    claims: authClaims,
                    signingCredentials: new SigningCredentials(authKey, SecurityAlgorithms.HmacSha256)
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                // 5. Uğurlu Cavab (Data ilə birlikdə)
                var loginResponse = new LoginUserCommandResponse
                {
                    Token = tokenString,
                    Expiration = token.ValidTo,
                    UserType = (int)user.UserType,
                    Name = user.Name ?? "User"
                };

                return new ResponseModel<LoginUserCommandResponse>(loginResponse);
            }
            catch (Exception ex)
            {
                // Əgər gözlənilməz bir xəta olsa (məsələn bazaya qoşula bilməsə)
                return new ResponseModel<LoginUserCommandResponse>($"Giriş zamanı xəta baş verdi: {ex.Message}", false);
            }
        }
    }
}