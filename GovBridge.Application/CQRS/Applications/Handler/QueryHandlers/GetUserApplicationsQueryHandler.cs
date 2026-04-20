using GovBridge.Application.CQRS.Applications.Query.Request;
using GovBridge.Application.CQRS.Applications.Query.Response;
using MediatR;
using Repository.Common;

namespace GovBridge.Application.CQRS.Applications.Query.Handler
{
    public class GetUserApplicationsQueryHandler : IRequestHandler<GetUserApplicationsQueryRequest, List<GetUserApplicationsQueryResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUserApplicationsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<GetUserApplicationsQueryResponse>> Handle(GetUserApplicationsQueryRequest request, CancellationToken cancellationToken)
        {
            // 🔍 Sənin UnitOfWork daxilindəki ApplicationRepository-dən GetAll() ilə məlumatları çəkirik
            var query = _unitOfWork.ApplicationRepository.GetAll()
                .Where(x => x.CitizenId == request.UserId && !x.IsDeleted);

            // 📋 Məlumatları sıralayıb Response modelinə (DTO) çeviririk
            var applications = query
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new GetUserApplicationsQueryResponse
                {
                    Id = x.Id,
                    ApplicationNumber = x.ApplicationNumber,
                    Country = x.Country,
                    Urgency = x.Urgency,
                    Status = "Gözləmədə",
                    CreatedDate = x.CreatedDate
                })
                .ToList(); // await yoxdur!

            return applications;
        }
    }
}