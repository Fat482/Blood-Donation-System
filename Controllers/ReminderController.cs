using System.Security.Claims;
using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReminderController : ControllerBase
    {
        private readonly IReminderService _reminderService;
        public ReminderController(IReminderService reminderService)
        {
            _reminderService = reminderService;
        }

        /// <summary>
        /// Checks if the user is eligible to donate blood and returns a reminder if applicable.
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("reminder")]  
        public async Task<ActionResult<DonationEligibilityDTO>> CheckDonationReminder()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; 
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int parsedUserId))
            {
                return BadRequest("ID người dùng không hợp lệ.");
            }
            try
            {
                var reminder = await _reminderService.CheckDonationReminderAsync(parsedUserId);
                return Ok(reminder);
            }
            catch (Exception)
            {
                return StatusCode(500, "Đã có lỗi xảy ra khi kiểm tra thông báo hiến máu.");
            }
        }
    }
}
