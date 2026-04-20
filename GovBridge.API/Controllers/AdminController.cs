using Microsoft.AspNetCore.Mvc;
using Repository.Common;
using System.Linq;
using Domain.Enums;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;
using GovBridge.Application.DTOs; // UpdateUserByAdminDto-nu buraya əlavə etdiyindən əmin ol

namespace GovBridge.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(GroupName = "admin")]
    // [Authorize(Roles = "1")] // Testlər bitdikdən sonra bu sətri açmağı unutma, Patron!
    public class AdminController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        #region 👥 İSTİFADƏÇİ İDARƏETMƏSİ

        // 1. Bütün İstifadəçilərin Siyahısı
        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = _unitOfWork.UserRepository.GetAll().ToList();
            var userList = users.Select(u => new {
                u.Id,
                u.Name,
                u.Surname,
                u.Email,
                u.UserType,
                u.CreatedDate
            }).OrderByDescending(x => x.CreatedDate).ToList();

            return Ok(new { isSuccess = true, data = userList });
        }

        // 2. Tək bir İstifadəçinin Detalları
        [HttpGet("GetUserDetails/{id}")]
        public async Task<IActionResult> GetUserDetails(int id)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(id);
            if (user == null) return NotFound(new { isSuccess = false, message = "İstifadəçi tapılmadı!" });

            return Ok(new { isSuccess = true, data = user });
        }

        // 3. Admin tərəfindən İstifadəçi Yenilənməsi (DTO ilə)
        [HttpPut("UpdateUserByAdmin/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserByAdminDto updatedData)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(id);
            if (user == null) return NotFound(new { isSuccess = false, message = "İstifadəçi tapılmadı!" });

            user.Name = updatedData.Name;
            user.Surname = updatedData.Surname;
            user.Email = updatedData.Email;

            _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { isSuccess = true, message = "Məlumatlar Admin tərəfindən yeniləndi." });
        }

        // 4. Rol Dəyişdirmə (Admin <-> Citizen)
        [HttpPut("ChangeUserRole/{id}")]
        public async Task<IActionResult> ChangeRole(int id, [FromBody] int newUserType)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(id);
            if (user == null) return NotFound();

            user.UserType = (UserType)newUserType;
            _unitOfWork.UserRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { isSuccess = true, message = "İstifadəçi statusu yeniləndi." });
        }

        // 5. İstifadəçini Silmək
        [HttpDelete("DeleteUser/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(id);
            if (user == null) return NotFound();

            if (user.UserType == UserType.Admin)
                return BadRequest(new { isSuccess = false, message = "Digər Admini silmək qadağandır!" });

            _unitOfWork.UserRepository.Delete(id); // Sənin repo int id qəbul edir
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { isSuccess = true, message = "İstifadəçi uğurla silindi." });
        }

        #endregion

        #region 📊 DASHBOARD STATİSTİKALARI

        [HttpGet("GetDashboardStats")]
        public async Task<IActionResult> GetStats()
        {
            var usersCount = _unitOfWork.UserRepository.GetAll().Count();
            var servicesCount = _unitOfWork.ServiceRepository.GetAll().Count();
            var appsCount = _unitOfWork.ApplicationRepository.GetAll().Count();

            return Ok(new
            {
                isSuccess = true,
                data = new
                {
                    totalUsers = usersCount,
                    totalServices = servicesCount,
                    totalApplications = appsCount,
                    systemStatus = "Aktiv",
                    serverTime = DateTime.Now.ToString("HH:mm")
                }
            });
        }

        #endregion
    }
}