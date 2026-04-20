using GovBridge.Application.CQRS.Applications.Command.Request;
using GovBridge.Application.CQRS.Applications.Query.Request;
using GovBridge.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GovBridge.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "v1")]
    public class ApplicationsController : BaseController
    {
        // 🛂 1. PASPORT MÜRACİƏTİ YARAT (Fayl ilə)
        [AllowAnonymous] // Test mərhələsi üçün açıqdır, sonra [Authorize] edilə bilər
        [HttpPost("CreatePassport")]
        public async Task<IActionResult> CreatePassport([FromForm] PassportApplicationDto dto)
        {
            var request = new CreatePassportApplicationCommandRequest(dto);
            var response = await Sender.Send(request);

            if (response.IsSuccess)
            {
                return Ok(new { isSuccess = true, applicationNumber = response.ApplicationNumber, message = "Müraciətiniz uğurla qeydə alındı!" });
            }

            return BadRequest(new { isSuccess = false, message = response.Message });
        }

        // 📱 2. İSTİFADƏÇİNİN ÖZ MÜRACİƏTLƏRİNİ GƏTİRMƏK (VAU EFFEKTİ ÜÇÜN!)
        [HttpGet("GetMyApplications")]
        [Authorize] // Yalnız giriş edənlər öz siyahısını görə bilsin
        public async Task<IActionResult> GetMyApplications()
        {
            // Token-dən istifadəçinin ID-sini avtomatik götürürük
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var request = new GetUserApplicationsQueryRequest { UserId = int.Parse(userId) };
            var response = await Sender.Send(request);

            return Ok(new { isSuccess = true, data = response });
        }

        // 📋 3. BÜTÜN MÜRACİƏTLƏRİ GƏTİR (Yalnız Admin - Role "1")
        [HttpGet("GetAll")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> GetAll([FromQuery] GetAllApplicationQueryRequest request)
        {
            var response = await Sender.Send(request);
            return Ok(new { isSuccess = true, data = response });
        }

        // 🔍 4. ID-YƏ GÖRƏ TƏK BİR MÜRACİƏTİ GƏTİR
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var request = new GetByIdApplicationQueryRequest { Id = id };
            var response = await Sender.Send(request);
            return Ok(new { isSuccess = true, data = response });
        }

        // 🔄 5. STATUSU VƏ YA MƏLUMATLARI YENİLƏ (Məs: Admin müraciəti təsdiqləyir)
        [HttpPut("Update")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Update([FromBody] UpdateApplicationCommandRequest request)
        {
            var response = await Sender.Send(request);
            return Ok(new { isSuccess = true, message = "Müraciət uğurla yeniləndi." });
        }

        // ❌ 6. MÜRACİƏTİ SİL
        [HttpDelete("{id}")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Delete(int id)
        {
            var request = new DeleteApplicationCommandRequest { Id = id };
            await Sender.Send(request);
            return Ok(new { isSuccess = true, message = "Müraciət silindi." });
        }
    }
}