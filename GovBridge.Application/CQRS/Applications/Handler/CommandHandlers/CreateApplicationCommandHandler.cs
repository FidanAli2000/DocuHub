using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Applications.Command.Request;
using GovBridge.Application.CQRS.Applications.Command.Response;
using GovBridge.Application.DTOs.InvoiceItemDtos;
using MediatR;
using Repository.Common;

namespace GovBridge.Application.CQRS.Applications.Handler.CommandHandlers
{
    public class CreateApplicationCommandHandler : IRequestHandler<CreateApplicationCommandRequest, ResponseModel<CreateApplicationCommandResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateApplicationCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseModel<CreateApplicationCommandResponse>> Handle(CreateApplicationCommandRequest request, CancellationToken cancellationToken)
        {
            // 🎯 1. Professional Müraciət Nömrəsi
            string generatedAppNumber = $"GB-{DateTime.Now.Year}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

            // 🎯 2. Yeni Müraciət Obyekti
            var newApp = new global::Application
            {
                CitizenId = request.CitizenId,
                EmployeeId = request.EmployeeId, // 👈 Bunu əlavə etdik
                ApplicationNumber = generatedAppNumber,
                ApplicationPriority = global::InvoiceType.Standard,

                // 🛡️ Bütün mütləq tarixləri doldururuq (BaseEntity xətası verməsin deyə)
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now,
                DeletedDate = DateTime.Now,
                IsDeleted = false,

                // 🎯 3. Detalları bağlayırıq
                Details = request.InvoiceItems.Select(item => new global::Domain.Entities.ApplicationDetail
                {
                    ServiceId = item.ServiceId,
                    Quantity = item.Quantity
                }).ToList()
            };

            try
            {
                // 🎯 4. Bazaya yazırıq
                await _unitOfWork.ApplicationRepository.CreateAsync(newApp);
                await _unitOfWork.SaveChangesAsync();

                // 🎯 5. Uğurlu Cavab
                var response = new CreateApplicationCommandResponse
                {
                    Id = newApp.Id,
                    ApplicationNumber = newApp.ApplicationNumber,
                    CitizenId = newApp.CitizenId,
                    InvoiceItems = newApp.Details.Select(item => new InvoiceItemRequestDto() // 👈 Bura () əlavə et
                    {
                        ServiceId = item.ServiceId,
                        Quantity = item.Quantity
                    }).ToList()
                };

                return new ResponseModel<CreateApplicationCommandResponse>(response);
            }
            catch (Exception ex)
            {
                // Daxili xətanı (InnerException) tutmaq üçün daha detallı mesaj
                var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return new ResponseModel<CreateApplicationCommandResponse>
                {
                    IsSuccess = false,
                    Message = $"SQL Xətası: {innerMessage}"
                };
            }
        }
    }
}