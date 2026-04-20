using Common.Exceptions;
using Common.GlobalExceptionsResponses;
using Domain.Entities;
using Domain.Enums;
using GovBridge.Application.Abstractions;
using GovBridge.Application.DTOs;
using Microsoft.Extensions.Configuration;
using Repository.Common;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System;

namespace GovBridge.Application.Services;

public class SentEmailService(IUnitOfWork unitOfWork, IConfiguration configuration) : ISentEmailService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IConfiguration _configuration = configuration;

    // Ortalaq Tənzimləmələr - appsettings.json-dan oxunur
    private string Host => "smtp.gmail.com";
    private int Port => 587;
    private string SenderEmail => "fidan.babayeva.contact@gmail.com";
    private string SenderPassword => "nerm vtpg cpii rxub"; // Sənin aldığın o 16 rəqəmli kod

    public async Task<ErrorResponse> SendEmailForForgetPassword(ForgetPasswordDto forgetPasswordDto)
    {
        var isExist = await _unitOfWork.UserRepository.GetUserByEmailAsync(forgetPasswordDto.Email);

        if (isExist == null)
            throw new BadRequestException("İstifadəçi tapılmadı");

        string securityKey = new Random().Next(100000, 1000000).ToString();
        string body = GetEmailBody("Şifrə Sıfırlama", securityKey);

        await SendSmtpClient(SenderEmail, forgetPasswordDto.Email, "Şifrə Sıfırlama Kodu", body, Host, Port, SenderPassword);

        await SaveToDatabase(forgetPasswordDto.Email, securityKey, OtpPurposes.ForgetPassword);
        return new ErrorResponse();
    }

    public async Task<ErrorResponse> SendEmailForRegistration(string email)
    {
        string securityKey = new Random().Next(100000, 1000000).ToString();
        string body = GetEmailBody("Qeydiyyat Təsdiqi", securityKey);

        await SendSmtpClient(SenderEmail, email, "Qeydiyyat Kodu", body, Host, Port, SenderPassword);

        await SaveToDatabase(email, securityKey, OtpPurposes.Registration);
        return new ErrorResponse();
    }

    public async Task<ErrorResponse> SendEmailForUpdateProfile(int userId)
    {
        var user = await _unitOfWork.UserRepository.GetByIdAsync(userId);
        if (user == null) throw new BadRequestException("İstifadəçi tapılmadı");

        string securityKey = new Random().Next(100000, 1000000).ToString();
        string body = GetEmailBody("Profil Yeniləmə", securityKey);

        await SendSmtpClient(SenderEmail, user.Email, "Profil Yeniləmə Kodu", body, Host, Port, SenderPassword);

        await SaveToDatabase(user.Email, securityKey, OtpPurposes.UpdateProfile);
        return new ErrorResponse();
    }

    // --- KÖMƏKÇİ METODLAR ---

    private async Task SaveToDatabase(string email, string key, OtpPurposes purpose)
    {
        var newEmail = new SentEmail()
        {
            SecurityKey = key,
            Email = email,
            Purpose = purpose
        };
        await _unitOfWork.SentEmailRepository.AddAsync(newEmail);
        await _unitOfWork.SaveChangesAsync();
    }

    private string GetEmailBody(string title, string key)
    {
        return $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <div style='padding: 20px; border: 1px solid #3498db; border-radius: 6px;'>
                    <h2 style='color: #3498db;'>{title}</h2>
                    <p>Təhlükəsizlik kodunu paylaşmayın. Kod 15 dəqiqə keçərlidir.</p>
                    <div style='background: #f0f0f0; padding: 10px; font-size: 20px; text-align: center; border: 1px solid #3498db;'>
                        <b>{key}</b>
                    </div>
                    <p style='font-size: 12px; color: #777;'>GovBridge Sistemi tərəfindən göndərilib.</p>
                </div>
            </body>
            </html>";
    }

    private async Task SendSmtpClient(string sender, string receiver, string sub, string content, string host, int port, string pass)
    {
        using MailMessage message = new MailMessage(sender, receiver, sub, content);
        message.IsBodyHtml = true;
        using SmtpClient smtpClient = new SmtpClient(host, port);
        smtpClient.Credentials = new NetworkCredential(sender, pass);
        smtpClient.EnableSsl = true;
        await smtpClient.SendMailAsync(message);
    }
}