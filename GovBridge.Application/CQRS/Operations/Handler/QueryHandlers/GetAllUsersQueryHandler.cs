using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Operations.Query;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Repository.Common;


namespace GovBridge.Application.CQRS.Operations.Handler.QueryHandlers
{
    // 🎯 Handler: MediatR tərəfindən idarə olunan və müraciəti bazaya yönləndirən hissə
    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQueryRequest, ResponseModel<List<GetAllUsersQueryResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllUsersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseModel<List<GetAllUsersQueryResponse>>> Handle(GetAllUsersQueryRequest request, CancellationToken cancellationToken)
        {
            // 🛡️ SQL-dən istifadəçiləri çəkirik və birbaşa Response DTO-ya (GetAllUsersQueryResponse) çeviririk
            var users = await _unitOfWork.UserRepository.GetAll()
         .Select(u => new GetAllUsersQueryResponse
         {
             Id = u.Id.ToString(), // .ToString() əlavə et
             Name = u.Name,
             Surname = u.Surname,
             Email = u.Email,
             // Burada rəqəm olaraq göndərmək daha təhlükəsizdir (Frontend üçün)
             UserType = (int)u.UserType
         })
                .ToListAsync(cancellationToken);

            // 💎 ResponseModel daxilində uğurlu nəticəni qaytarırıq
            return new ResponseModel<List<GetAllUsersQueryResponse>>(users);
        }
    }
}