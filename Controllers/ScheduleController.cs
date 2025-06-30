using System.Security.Claims;
using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
        /// Registers a blood donation or transfusion schedule for a user (donor or recipient).
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Authorize(Roles = "Donor,Staff" )]
        [HttpPost("schedule")]
        public async Task<IActionResult> RegisterSchedule([FromBody] ScheduleRegistrationDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _scheduleService.RegisterScheduleAsync(dto);
            return Ok(new { message = result });
        }

        /// <summary>
        /// Retrieves all schedules, including those of donors and recipients, for staff members.
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "Staff")]
        [Authorize(Policy = "AdminOnly")]
        [HttpGet("get-all-schedule")]

        public async Task<IActionResult> GetAllSchedules()
        {
            var schedules = await _scheduleService.GetAllSchedulesAsync();
            return Ok(schedules);
        }

        /// <summary>
        /// Retrieves schedules for the week of a specified date, including all donors and recipients.
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet("week")]
        public async Task<IActionResult> GetSchedulesByWeek([FromQuery] DateOnly date)
        {
            var result = await _scheduleService.GetSchedulesByWeekAsync(date);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves schedules for a specific month, including all donors and recipients.
        /// </summary>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        [HttpGet("month")]
        public async Task<IActionResult> GetSchedulesByMonth([FromQuery] int year, [FromQuery] int month)
        {
            var result = await _scheduleService.GetSchedulesByMonthAsync(year, month);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves all schedules for the currently authenticated user, including their roles as donor, recipient, or staff.
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpGet("get-my-schedule")]
        public async Task<IActionResult> GetMySchedule()
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var schedules = await _scheduleService.GetAllScheduleByUserIdAsync(userId);
            return Ok(schedules);
        }

    }
}
