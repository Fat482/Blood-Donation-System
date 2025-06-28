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
        [HttpGet("get-profile")]
        [Authorize(Roles = "Donor, Recipient")]
        public async Task<IActionResult> GetMyProfile()
        {
            int userId = GetUserId();
            var profile = await _memProfileService.ViewOwnProfileAsync(userId);

            return profile == null ? NotFound() : Ok(profile);
        }
        [HttpPut("update-profile")]
        [Authorize(Roles = "Donor,Recipient")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateUserProfileDTO dto)
        {
            int userId = GetUserId();
            bool ok = await _memProfileService.UpdateOwnProfileAsync(userId, dto);

            return ok ? NoContent() : BadRequest("Update failed");
        }
        [HttpGet]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> GetAllProfiles()
        {
            var list = await _memProfileService.ViewAllUserProfile();
            return Ok(list);
        }
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> DeleteProfile([FromRoute] int id)
        {
            bool ok = await _memProfileService.DeleteUserProfileAsync(id);
            return ok ? NoContent() : NotFound();
        }
    }
}
