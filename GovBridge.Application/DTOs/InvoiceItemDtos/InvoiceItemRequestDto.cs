namespace GovBridge.Application.DTOs.InvoiceItemDtos;

public class InvoiceItemRequestDto
{
    public int ServiceId { get; set; } // Bizim proyektin standartı (Müəllimdə ProductId)
    public int Quantity { get; set; }  // Bizim proyektin standartı (Müəllimdə də belədir)

    // Digər sahələr (Ehtiyac varsa qala bilər, amma Handler üçün yuxarıdakılar şərtdir)
    public string? Name { get; set; }
    public decimal Price { get; set; }
}