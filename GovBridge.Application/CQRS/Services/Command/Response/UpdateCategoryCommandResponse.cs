namespace GovBridge.Application.CQRS.Services.Command.Response;

public class UpdateServiceCommandResponse
{
    // Müəllimdə boş olsa da, biz bunları əlavə edirik ki, 
    // yenilənmiş məlumatı ekranda görə bilək:
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}