using MediatR;
using Common.GlobalExceptionsResponses.Generics; // ResponseModel-in yerləşdiyi yer
using GovBridge.Application.CQRS.Services.Command.Response;

namespace GovBridge.Application.CQRS.Services.Command.Request;

// Diqqət: Geri dönüş tipi Handler-dəki ilə eyni olmalıdır! ✅
public class CreateServiceCommandRequest : IRequest<ResponseModel<CreateServiceCommandResponse>>
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int DocumentTypeId { get; set; }
}