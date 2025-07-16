using System.Security.Claims;
using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;

        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        /// <summary>
        /// Creates a new workshift based on the provided details in the DTO.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("create-workshift")]
        public async Task<IActionResult> CreateWorkshift([FromBody] CreateWorkshiftDTO dto)
        {
            try
            {
                await _scheduleService.CreateWorkshiftAsync(dto);
                return Ok(new { message = "Tạo ca làm việc thành công." });
            }
            catch (DbUpdateException dbEx)
            {
                return BadRequest(new { message = dbEx.InnerException?.Message ?? dbEx.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// Registers a new schedule for blood donation based on the provided details in the DTO.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Authorize(Roles = "Donor,Staff")]
        [HttpPost("schedule")]
        public async Task<IActionResult> RegisterSchedule([FromBody] ScheduleRegistrationDTO dto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("Dữ liệu đăng ký không hợp lệ.");
            }

            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return BadRequest("Không xác định được người dùng. Vui lòng đăng nhập lại.");
                }
                int userID = int.Parse(userIdClaim.Value);

                var result = await _scheduleService.RegisterScheduleAsync(dto, userId);
                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi đăng ký lịch: {ex.Message}");
            }
        }

        [Authorize(Roles = "Staff")]
        [Authorize(Policy = "AdminOnly")]
        [HttpGet("get-all-schedule")]
        public async Task<IActionResult> GetAllSchedules()
        {
            try
            {
                var schedules = await _scheduleService.GetAllSchedulesAsync();
                return Ok(schedules);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Không thể lấy danh sách lịch: {ex.Message}");
            }
        }

        [HttpGet("week")]
        public async Task<IActionResult> GetSchedulesByWeek([FromQuery] DateOnly date)
        {
            try
            {
                var result = await _scheduleService.GetSchedulesByWeekAsync(date);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi lấy lịch theo tuần: {ex.Message}");
            }
        }

        [HttpGet("month")]
        public async Task<IActionResult> GetSchedulesByMonth([FromQuery] int year, [FromQuery] int month)
        {
            try
            {
                var result = await _scheduleService.GetSchedulesByMonthAsync(year, month);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi lấy lịch theo tháng: {ex.Message}");
            }
        }

        [Authorize]
        [HttpGet("get-my-schedule")]
        public async Task<IActionResult> GetMySchedule()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return BadRequest("Không xác định được người dùng. Vui lòng đăng nhập lại.");
            }

            try
            {
                var schedules = await _scheduleService.GetAllScheduleByUserIdAsync(userId);
                return Ok(schedules);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Không tìm thấy lịch cho người dùng này.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Đã xảy ra lỗi khi lấy lịch của bạn: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy danh sách lịch hẹn có trạng thái 'Pending'
        /// </summary>

        [HttpGet("pending")]
        public async Task<ActionResult<List<ScheduleDTO>>> GetPendingSchedules()
        {
            var result = await _scheduleService.GetSchedulesByStatusAsync("Pending");
            return Ok(result);
        }

        /// <summary>
        /// Lấy danh sách lịch hẹn đã được xác nhận ('Confirmed')
        /// </summary>

        [HttpGet("confirmed")]
        public async Task<ActionResult<List<ScheduleDTO>>> GetConfirmedSchedules()
        {
            var result = await _scheduleService.GetSchedulesByStatusAsync("Confirmed");
            return Ok(result);
        }

        [HttpDelete("cancel/{scheduleId}")]
        [Authorize(Roles = "Donor,Recipient")]
        public async Task<IActionResult> CancelSchedule(int scheduleId)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized("Không xác định được người dùng.");

            var result = await _scheduleService.CancelUserScheduleAsync(scheduleId, userId);
            if (result == "Hủy lịch thành công.")
                return Ok(new { success = true, message = result });

            return BadRequest(new { success = false, message = result });
        }

    }
}
