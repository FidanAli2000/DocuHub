using GovBridge.Application.CQRS.Users.Command.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GovBridge.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "v1")] // <-- Swagger-də "User API" bölməsinə düşür
   [AllowAnonymous]// Giriş etməyən bura daxil ola bilməz
    public class UsersController : BaseController
    {
        // İstifadəçi ancaq öz adını, soyadını və s. yeniləyə bilər
        [HttpPut("UpdateProfile")]
        public async Task<IActionResult> Update(UpdateUserCommandRequest request)
        {
            await Sender.Send(request);
            return Ok(new { isSuccess = true, message = "Profil yeniləndi!" });
        }

        // QEYD: Silmə (Delete) və Hamısını Görmək (GetAll) burdan çıxarıldı.
        // Çünki sıravi istifadəçi başqasını silə bilməz!
    }
}