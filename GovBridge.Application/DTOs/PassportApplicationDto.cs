using Microsoft.AspNetCore.Http; // 👈 Bu sətrin altındakı qırmızı xətt itməlidir

namespace GovBridge.Application.DTOs;

public class PassportApplicationDto
{
    public string Country { get; set; }
    public string Urgency { get; set; }
    public string Reason { get; set; }

    // 📁 Bu hissə artıq qırmızı olmamalıdır
    public IFormFile File { get; set; }
}