using System.Security.Claims;
using DocumentFormat.OpenXml.Wordprocessing;
using DuyBranch.Models.DTO;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/workshifts")]
    //[Authorize(Roles = "Staff")]
    //[Authorize(Policy = "AdminOnly")]
    public class WorkshiftController : ControllerBase
    {
        private readonly IWorkshiftService _workshiftService;
        private readonly IScheduleRepository _scheduleRepository;

        public WorkshiftController(IWorkshiftService workshiftService, IScheduleRepository scheduleRepository)
        {
            _workshiftService = workshiftService;
            _scheduleRepository = scheduleRepository;
        }

        /// <summary>
        /// Assigns a workshift to a staff member for a specific date and time.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("assign-workshift")]
        public async Task<IActionResult> AssignWorkshift([FromBody] AssignWorkshiftDTO dto)
        {
            bool success = await _workshiftService.AssignWorkshiftAsync(dto);

            return success
                ? Ok("Đã giao ca làm việc thành công")
                : BadRequest("Không thể chỉ định ca làm việc.");
        }

        /// <summary>
        /// Retrieves workshifts for a specific date, including all staff members.
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet("week")]
        public async Task<IActionResult> GetWorkshiftByWeek([FromQuery] DateOnly date)
        {
            var result = await _workshiftService.GetWorkshiftByWeekAsync(date);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves all workshifts for a specific date, optionally filtered by location.
        /// </summary>
        /// <param name="date"></param>
        /// <param name="location"></param>
        /// <returns></returns>
        [HttpGet("get-all-workshifts")]
        public async Task<IActionResult> GetWorkshifts([FromQuery] DateOnly date, [FromQuery] string? location = null)
        {
            var workshifts = await _scheduleRepository.GetAllSchedulesAsync();

            var filtered = workshifts
                .Where(w => w.Type == "Workshift" && w.Date == date);

            if (!string.IsNullOrEmpty(location))
                filtered = filtered.Where(w => w.Location == location);

            return Ok(filtered);
        }

        /// <summary>
        /// Retrieves all workshifts assigned to the currently authenticated user (staff member).
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("get-my-workshift")]
        public async Task<IActionResult> GetMyWorkshift()
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var workshifts = await _workshiftService.GetAllWorkshiftByUserId(userId);
            return Ok(workshifts);
        }
    }
}
