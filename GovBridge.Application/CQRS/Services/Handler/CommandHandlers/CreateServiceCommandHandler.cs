using MediatR;
using Repository.Common;
using Domain.Entities;
using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Services.Command.Request;
using GovBridge.Application.CQRS.Services.Command.Response;
using System.Threading;
using System.Threading.Tasks;
using System;

namespace GovBridge.Application.CQRS.Services.Handler.CommandHandlers;

public class CreateServiceCommandHandler : IRequestHandler<CreateServiceCommandRequest, ResponseModel<CreateServiceCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateServiceCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<CreateServiceCommandResponse>> Handle(CreateServiceCommandRequest request, CancellationToken cancellationToken)
    {
        // 1. Domain Entity (Xidmət) obyekti yaradırıq
        // Qeyd: request-dən gələn bütün sahələri bura mənimsədirik
        var newService = new Service
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            DocumentTypeId = request.DocumentTypeId,
            CreatedDate = DateTime.Now,
            IsDeleted = false // Əgər BaseEntity-də varsa mütləq qeyd edək
        };

        // 2. UnitOfWork vasitəsilə Repository-yə əlavə edirik
        // SQL-ə real yazılma bu sətirdə baş verir
        await _unitOfWork.ServiceRepository.AddAsync(newService);
        await _unitOfWork.SaveChangesAsync();

        // 3. Uğurlu cavab (Response) hazırlayırıq
        var response = new CreateServiceCommandResponse
        {
            Id = newService.Id,
            Name = newService.Name
        };

        // 4. ResponseModel daxilində geri qaytarırıq
        return new ResponseModel<CreateServiceCommandResponse>(response);
    }
}