using Domain.Entities;
using Domain.Enums;
using GovBridge.Application.Abstractions;
using GovBridge.Application.CQRS.Applications.Command.Request;
using GovBridge.Application.CQRS.Applications.Command.Response;
using MediatR;
using Repository.Common;
using System.IO;

namespace GovBridge.Application.CQRS.Applications.Command.Handler;

public class CreatePassportApplicationCommandHandler : IRequestHandler<CreatePassportApplicationCommandRequest, CreatePassportApplicationCommandResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreatePassportApplicationCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CreatePassportApplicationCommandResponse> Handle(CreatePassportApplicationCommandRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var data = request.PassportData;

            // 1. 📂 Faylın yadda saxlanılması
            string wwwRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string uploadPath = Path.Combine(wwwRootPath, "uploads", "passports");
            if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(data.File.FileName);
            string filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await data.File.CopyToAsync(stream);
            }

            // 2. 📝 Entity Yaradılması (ARTIQ BÜTÜN SAHƏLƏR VAR!)
            var newApp = new global::Application
            {
                ApplicationNumber = "PB-" + new Random().Next(10000, 99999).ToString(),

                // Swagger-dən gələn real məlumatlar:
                Country = data.Country,
                Urgency = data.Urgency,
                Description = data.Reason,
                FilePath = "/uploads/passports/" + fileName, // Baza üçün fayl yolu

                // Bazadakı digər məcburi sahələr:
                EmployeeId = 1,
                CitizenId = 1,
                ApplicationPriority = (InvoiceType)1,
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now,
                DeletedDate = DateTime.Now,
                IsDeleted = false
            };

            // 3. 💾 Bazaya yazma
            await _unitOfWork.ApplicationRepository.CreateAsync(newApp);
            await _unitOfWork.SaveChangesAsync();

            return new CreatePassportApplicationCommandResponse
            {
                IsSuccess = true,
                Message = "Müraciətiniz bütün detalları ilə bazaya yazıldı! 🚀",
                ApplicationNumber = newApp.ApplicationNumber
            };
        }
        catch (Exception ex)
        {
            return new CreatePassportApplicationCommandResponse
            {
                IsSuccess = false,
                Message = "Xəta: " + (ex.InnerException?.Message ?? ex.Message)
            };
        }
    }
}