using Domain.Enums; // Bu hissənin qırmızı yanmaması üçün Enum-un olmalıdır

namespace GovBridge.Application.CQRS.Users.Query.Response;

public class GetAllUserQueryResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string Email { get; set; } = null!;
    public UserType UserType { get; set; }
}