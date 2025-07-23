using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BloodDonationSupportSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IMemProfileService _memProfileService;
        public ProfileController (IMemProfileService memProfileService)
        {
            _memProfileService = memProfileService;
        }
        private int GetUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        }

        /// <summary>
        /// Lấy thông tin hồ sơ của người dùng hiện tại.
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-profile")]
        [Authorize]
        public async Task<IActionResult> GetMyProfile()
        {
            int userId = GetUserId();
            var profile = await _memProfileService.ViewOwnProfileAsync(userId);

            return profile == null ? NotFound("Không tìm thấy hồ sơ") : Ok(profile);
        }

        /// <summary>
        /// Cập nhật thông tin hồ sơ của người dùng hiện tại.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("update-profile")]
        [Authorize]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateUserProfileDTO dto)
        {
            int userId = GetUserId();
            bool ok = await _memProfileService.UpdateOwnProfileAsync(userId, dto);

            return ok ? Ok("Cập nhật thành công") : BadRequest("Cập nhật thất bại");
        }

        /// <summary>
        /// Lấy tất cả hồ sơ người dùng (chỉ dành cho Staff).
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> GetAllProfiles()
        {
            var list = await _memProfileService.ViewAllUserProfile();
            return Ok(list);
        }

        /// <summary>
        /// Xóa hồ sơ người dùng theo ID (chỉ dành cho Staff).
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> DeleteProfile([FromRoute] int id)
        {
            bool ok = await _memProfileService.DeleteUserProfileAsync(id);
            return ok ? Ok("Xóa thành công") : NotFound("Không tìm thấy hồ sơ");
        }
    }
}
