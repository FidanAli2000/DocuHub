using GovBridge.Application.CQRS.Applications.Query.Response;
using MediatR;
// Öz Response klasının namespace-ini əlavə et

namespace GovBridge.Application.CQRS.Applications.Query.Request
{
    public class GetUserApplicationsQueryRequest : IRequest<List<GetUserApplicationsQueryResponse>>
    {
        public int UserId { get; set; }
    }
}