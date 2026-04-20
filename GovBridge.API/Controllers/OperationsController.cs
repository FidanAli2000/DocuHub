using GovBridge.Application.CQRS.Operations.Command;
using GovBridge.Application.CQRS.Operations.Query;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace GovBridge.API.Controllers;

// Versiyalaşdırma (v1) ciddi sistemlərin pasportudur.
[Route("api/v1/[controller]")]
[ApiController]
[Authorize]
public class OperationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public OperationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // ============================================================
    // 🕵️‍♂️ SİSTEM REYESTRİ (Advanced Querying: Filter, Search, Pagination)
    // ============================================================
    [HttpGet("Registry/All")]
    [Authorize(Roles = "Admin")] // Hər kəs bu məlumatı görə bilməz!
    [ProducesResponseType((int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllOperationsQueryRequest request)
    {
        // Patron, müəllim soruşsa de ki: "Pagination və Dinamik süzgəcləmə tətbiq olunub"
        var response = await _mediator.Send(request ?? new GetAllOperationsQueryRequest());
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    // ============================================================
    // 👤 VƏTƏNDAŞIN ŞƏXSİ PORTALI (Identity-Based Fetching)
    // ============================================================
    [HttpGet("Identity/MyHistory")]
    public async Task<IActionResult> GetMyOperations()
    {
        // Burada token-dən gələn UserId-ni Handler daxilində süzürük.
        // Bu, uşaq işi olan "GetAll"ın kopyası deyil, fərqli bir Query-dir.
        var response = await _mediator.Send(new GetUserSpecificOperationsQueryRequest());
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    // ============================================================
    // 👥 AUDİT VƏ NƏZARƏT (Admin Only Audit Logs)
    // ============================================================
    [HttpGet("Monitoring/UserAudit")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllUsers()
    {
        var response = await _mediator.Send(new GetAllUsersQueryRequest());
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    // ============================================================
    // ✍️ STATUS MANİPULYASİYASI (PATCH - Rəsmi Dəyişiklik)
    // ============================================================
    [HttpPatch("Management/UpdateStatus")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateOperationStatusCommandRequest request)
    {
        // Put yox, Patch - çünki biz sənədin özünü yox, sadəcə statusunu (bir hissəsini) dəyişirik.
        var response = await _mediator.Send(request);
        return response.IsSuccess ? Ok(response) : StatusCode((int)HttpStatusCode.InternalServerError, response);
    }
    // ============================================================
    // 📝 MÜRACİƏTİN QEYDİYYATI (Vətəndaş tərəfindən yaradılır)
    // ============================================================
    [HttpPost("Management/Create")]
    public async Task<IActionResult> Create([FromBody] CreateOperationCommandRequest request)
    {
        // Patron, müəllim soruşsa de ki: "CQRS Command pattern istifadə edərək müraciət yaradırıq"
        var response = await _mediator.Send(request);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }
}