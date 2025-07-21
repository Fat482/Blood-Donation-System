using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Implementations;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BloodDonationSupportSystem.Controllers
{
    [ApiController]
    [Route("api/workshifts")]
    //[Authorize(Roles = "Staff")]
    //[Authorize(Policy = "AdminOnly")]
    public class WorkshiftController : ControllerBase
    {
        private readonly IWorkshiftService _workshiftService;
        private readonly IScheduleService _scheduleService;

        public WorkshiftController(IWorkshiftService workshiftService, IScheduleService scheduleService )
        {
            _workshiftService = workshiftService;
            _scheduleService = scheduleService;
        }

        /// <summary>
        /// Gán ca làm việc cho nhân sự dựa trên thông tin trong DTO.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("assign-workshift")]
        public async Task<IActionResult> AssignWorkshift([FromBody] AssignWorkshiftDTO dto)
        {
            try
            {
                bool success = await _workshiftService.AssignWorkshiftAsync(dto);
                return success
                    ? Ok("Đã giao ca làm việc thành công.")
                    : BadRequest("Không thể chỉ định ca làm việc. Vui lòng kiểm tra dữ liệu hoặc trạng thái nhân sự.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi giao ca làm việc: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy danh sách ca làm việc theo tuần.
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet("week")]
        public async Task<IActionResult> GetWorkshiftByWeek([FromQuery] DateOnly date)
        {
            try
            {
                var result = await _workshiftService.GetWorkshiftByWeekAsync(date);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Không thể lấy dữ liệu ca làm việc theo tuần: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy danh sách tất cả ca làm việc theo ngày và địa điểm (nếu có).
        /// </summary>
        /// <param name="date"></param>
        /// <param name="location"></param>
        /// <returns></returns>
        [HttpGet("get-all-workshifts")]
        public async Task<IActionResult> GetWorkshifts([FromQuery] DateOnly date, [FromQuery] string? location = null)
        {
            try
            {
                var workshifts = await _scheduleService.GetWorkshiftsByDateAndLocationAsync(date, location);
                return Ok(workshifts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Không thể lấy danh sách ca làm việc: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy ca làm việc cá nhân của người dùng đã đăng nhập.
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("get-my-workshift")]
        public async Task<IActionResult> GetMyWorkshift()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return BadRequest("Không thể xác định người dùng. Vui lòng đăng nhập lại.");
            }

            try
            {
                var workshifts = await _workshiftService.GetAllWorkshiftByUserId(userId);
                return Ok(workshifts);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Không tìm thấy ca làm việc nào cho người dùng này.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi lấy ca làm việc cá nhân: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy chi tiết ca làm việc theo ngày, ca và địa điểm.
        /// </summary>
        /// <param name="date"></param>
        /// <param name="shift"></param>
        /// <param name="location"></param>
        /// <returns></returns>
        [HttpGet("workshift-detail")]
        [Authorize(Roles = "Staff")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetWorkshiftDetail([FromQuery] DateOnly date, [FromQuery] string shift, [FromQuery] string location)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(shift) || string.IsNullOrWhiteSpace(location))
                    return BadRequest("Thiếu thông tin ca hoặc địa điểm.");

                var result = await _workshiftService.GetWorkshiftDetailAsync(date, shift, location);
                if (result == null)
                    return NotFound("Không tìm thấy ca làm việc phù hợp với yêu cầu.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi lấy chi tiết ca làm việc: {ex.Message}");
            }
        }

    }
}
