using Domain.BaseEntities;

namespace Domain.Entities;

public class Operation : BaseEntity // Əgər BaseEntity istifadə edirsənsə
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public string Title { get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsDeleted { get; set; } // 🔥 Bunu mütləq əlavə et!
}