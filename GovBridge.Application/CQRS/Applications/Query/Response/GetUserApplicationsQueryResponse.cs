namespace GovBridge.Application.CQRS.Applications.Query.Response
{
    public class GetUserApplicationsQueryResponse
    {
        public int Id { get; set; }
        public string ApplicationNumber { get; set; }
        public string Country { get; set; }
        public string Urgency { get; set; }
        public string Status { get; set; } // "Gözləmədə", "Təsdiqləndi" və s.
        public DateTime CreatedDate { get; set; }
    }
}