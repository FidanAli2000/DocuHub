using Domain.BaseEntities;
using Domain.Entities;
using GovBridge.Domain.Entities;

public class Application : BaseEntity
{
    public string ApplicationNumber { get; set; }
    public string Country { get; set; } // 🌍 Əlavə edildi
    public string Urgency { get; set; } // ⚡ Əlavə edildi
    public string FilePath { get; set; } // 📁 Fayl yolu üçün
    public string Description { get; set; } // 📝 Qeyd üçün
    public string Status { get; set; } = "Gözləmədə"; // Default olaraq belə qalsın

    public int EmployeeId { get; set; }
    public int CitizenId { get; set; }
    public InvoiceType ApplicationPriority { get; set; }
    public int? SellApplicationId { get; set; }

    public virtual ICollection<ApplicationDetail> Details { get; set; } = new List<ApplicationDetail>();
}