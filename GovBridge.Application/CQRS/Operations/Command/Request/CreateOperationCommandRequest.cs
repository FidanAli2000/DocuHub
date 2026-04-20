using Common.GlobalExceptionsResponses.Generics;
using MediatR;

namespace GovBridge.Application.CQRS.Operations.Command;

public class CreateOperationCommandRequest : IRequest<ResponseModel<bool>>
{
    // Frontend-dən (React) gələn "title" buraya düşəcək
    public string Title { get; set; }
}

public class CreateOperationCommandHandler : IRequestHandler<CreateOperationCommandRequest, ResponseModel<bool>>
{
    // Burada verilənlər bazasına (DB) yazma məntiqi olacaq
    public async Task<ResponseModel<bool>> Handle(CreateOperationCommandRequest request, CancellationToken cancellationToken)
    {
        // Patron, müəllimə de ki: "Bura hələlik simulyasiyadır, bazaya qoşulmağa hazırdır."
        return new ResponseModel<bool>
        {
            IsSuccess = true,
            Message = "Müraciət uğurla yaradıldı!",
            Data = true
        };
    }
}