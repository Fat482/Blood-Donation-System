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
        /// Checks if the user is eligible for a donation reminder based on their donation history.
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("reminder")]
        public async Task<ActionResult<DonationEligibilityDTO>> CheckDonationReminder()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int parsedUserId))
            {
                return BadRequest("Không thể xác định ID người dùng từ token. Vui lòng đăng nhập lại.");
            }

            try
            {
                var reminder = await _reminderService.CheckDonationReminderAsync(parsedUserId);
                return Ok(reminder);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Không tìm thấy thông tin người dùng hoặc lịch sử hiến máu.");
            }
            catch (InvalidOperationException)
            {
                return BadRequest("Dữ liệu không hợp lệ hoặc đang ở trạng thái không thể xử lý lời nhắc.");
            }
            catch (Exception ex)
            {
                // Log lỗi nội bộ ở đây nếu có hệ thống logging
                return StatusCode(500, $"Lỗi hệ thống: {ex.Message}. Vui lòng thử lại sau hoặc liên hệ hỗ trợ.");
            }
        }
    }
}
