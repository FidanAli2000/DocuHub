using Domain.Enums;

namespace GovBridge.Application.CQRS.Auth.Command.Response
{
    public class RegistrationUserCommandResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string FinCode { get; set; } // 🔥 Cavabda da görünsün
        public UserType UserType { get; set; }
    }
}