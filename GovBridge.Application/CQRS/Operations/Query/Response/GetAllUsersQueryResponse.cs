namespace GovBridge.Application.CQRS.Operations.Query
{
    public class GetAllUsersQueryResponse
    {
        public string Id { get; set; } // Bu string olmalıdır
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public int UserType { get; set; } // 1: Admin, 2: Citizen
    }
}