using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DuyBranch.Controllers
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
        /// Retrieves the profile of the currently authenticated user.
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
        /// Updates the profile of the currently authenticated user with the provided details.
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
        /// Retrieves all user profiles for staff members, including details about each user.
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
        /// Deletes a user profile by its ID. This action is restricted to staff members.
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
