using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Operations.Query;
using MediatR;
using Microsoft.EntityFrameworkCore; // 🔥 Bura mütləqdir (ToListAsync üçün)
using Repository.Common;

namespace GovBridge.Application.CQRS.Operations.Handler.QueryHandlers
{
    public class GetAllOperationsQueryHandler : IRequestHandler<GetAllOperationsQueryRequest, ResponseModel<List<GetAllOperationsQueryResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllOperationsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseModel<List<GetAllOperationsQueryResponse>>> Handle(GetAllOperationsQueryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                // 1. Repository-dən sorğunu alırıq (IQueryable)
                var query = _unitOfWork.OperationRepository.GetAll();

                // 2. Süzgəclər (Filtering) - Müəllimin ən sevdiyi hissə
                if (!string.IsNullOrEmpty(request.Status))
                {
                    query = query.Where(x => x.Status == request.Status.ToUpper());
                }

                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => x.Title.Contains(request.SearchTerm));
                }

                // 3. Datanı çəkirik və Response modelinə çeviririk
                var result = await query
                    .OrderByDescending(x => x.CreatedAt)
                    .Select(x => new GetAllOperationsQueryResponse
                    {
                        Id = x.Id,
                        Title = x.Title,
                        Status = x.Status,
                        CreatedAt = x.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                        UserFullName = "Vətəndaş" // Hələlik statik, sonra Join edərik
                    })
                    .ToListAsync(cancellationToken);

                return new ResponseModel<List<GetAllOperationsQueryResponse>>(result);
            }
            catch (Exception ex)
            {
                // Xəta baş verərsə ResponseModel daxilində geri döndəririk
                return new ResponseModel<List<GetAllOperationsQueryResponse>>($"Məlumat çəkilərkən xəta: {ex.Message}", false);
            }
        }
    }
}