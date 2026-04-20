using Domain.BaseEntities;
using Domain.Enums;

namespace Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }

    // 🔥 Müəllimin tələbi və dövlət portalının açarı: FİN KOD
    // Mütləq string olmalıdır, çünki rəqəm və hərflərdən ibarətdir (məs: 7ABC123)
    public string FinCode { get; set; }

    public UserType UserType { get; set; }
}