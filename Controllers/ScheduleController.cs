using System.Security.Claims;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Controllers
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
        /// Tạo mới một ca làm việc dựa trên thông tin trong DTO.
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
        /// Tạo mới một lịch hẹn dựa trên thông tin trong DTO.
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

        /// <summary>
        /// Lấy danh sách tất cả lịch hẹn.
        /// </summary>
        /// <returns></returns>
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

        /// <summary>
        /// Láy danh sách lịch hẹn theo tuần dựa trên ngày tham chiếu.
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Lấy danh sách lịch hẹn theo tháng dựa trên năm và tháng.
        /// </summary>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Lấy lịch hẹn của người dùng hiện tại.
        /// </summary>
        /// <returns></returns>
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
        /// Lấy danh sách lịch hẹn đang chờ xác nhận ('Pending')
        /// </summary>
        /// <returns></returns>
        [HttpGet("pending")]
        public async Task<ActionResult<List<ScheduleDTO>>> GetPendingSchedules()
        {
            var result = await _scheduleService.GetSchedulesByStatusAsync("Pending");
            return Ok(result);
        }

        /// <summary>
        /// Lấy danh sách lịch hẹn đã xác nhận ('Confirmed')
        /// </summary>
        /// <returns></returns>
        [HttpGet("confirmed")]
        public async Task<ActionResult<List<ScheduleDTO>>> GetConfirmedSchedules()
        {
            var result = await _scheduleService.GetSchedulesByStatusAsync("Confirmed");
            return Ok(result);
        }

        /// <summary>
        /// Hủy lịch hẹn của người dùng hiện tại.
        /// </summary>
        /// <param name="scheduleId"></param>
        /// <returns></returns>
        [HttpDelete("cancel/{scheduleId}")]
        [Authorize(Roles = "Donor,Recipient")]
        public async Task<IActionResult> CancelSchedule(int scheduleId)
        {
            try
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdStr, out int userId))
                    return Unauthorized("Không xác định được người dùng từ token.");

                var result = await _scheduleService.CancelUserScheduleAsync(scheduleId, userId);

                if (result == "Hủy lịch thành công.")
                    return Ok(new { success = true, message = result });

                return BadRequest(new { success = false, message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = $"Đã xảy ra lỗi hệ thống khi hủy lịch: {ex.Message}"
                });
            }
        }


    }
}
