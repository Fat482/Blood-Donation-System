using DuyBranch.Models.DTO;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Implementations;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DuyBranch.Controllers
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

        [HttpGet("workshift-detail")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> GetWorkshiftDetail([FromQuery] DateOnly date, [FromQuery] string shift, [FromQuery] string location)
        {
            var result = await _workshiftService.GetWorkshiftDetailAsync(date, shift, location);
            if (result == null)
                return NotFound("Không tìm thấy ca làm việc.");

            return Ok(result);
        }

    }
}
