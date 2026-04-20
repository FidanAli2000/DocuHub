using GovBridge.API.Controllers;
using GovBridge.Application.CQRS.Services.Command.Request;
using GovBridge.Application.CQRS.Services.Query.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
[ApiExplorerSettings(GroupName = "v1")] // <-- Hər kəs görsün
public class ServicesController : BaseController
{
    // 1. Hamı üçün (Məsələn: Portalda xidmətləri görmək)
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] GetAllServiceQueryRequest request) => Ok(await Sender.Send(request));

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id) => Ok(await Sender.Send(new GetByIdServiceQueryRequest { Id = id }));

    // --- 🔐 DİQQƏT: Admin işləri ---
    // Bu hissələri əslində AdminController-ə də daşıya bilərsən, 
    // amma burada saxlayırsansa mütləq [Authorize(Roles = "1")] (və ya Admin) qoymalısan.

    [HttpPost]
    [Authorize(Roles = "1")] // UserRoles.Admin əvəzinə birbaşa rəqəm və ya Enum yoxla
    public async Task<IActionResult> AddAsync([FromBody] CreateServiceCommandRequest request) => Ok(await Sender.Send(request));

    [HttpDelete("{id}")]
    [Authorize(Roles = "1")]
    public async Task<IActionResult> Delete(int id) { /* ... */ return NoContent(); }
}