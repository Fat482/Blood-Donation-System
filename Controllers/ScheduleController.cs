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
        private readonly IScheduleService _bloodScheduleService;

        public ScheduleController(IScheduleService bloodScheduleService)
        {
            _bloodScheduleService = bloodScheduleService;
        }
        /// <summary>
        /// Registers a blood donation or transfusion schedule for a user (donor or recipient).
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Authorize(Roles = "Donor,Recipient,Staff" )]
        [HttpPost("schedule")]
        public async Task<IActionResult> RegisterSchedule([FromBody] BloodScheduleRegistrationDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _bloodScheduleService.RegisterScheduleAsync(dto);
            return Ok(new { message = result });
        }
        /// <summary>
        /// Retrieves all blood donation or transfusion schedules.
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "Staff")]
        [HttpGet("get-all/schedule")]
        public async Task<IActionResult> GetAllSchedules()
        {
            var schedules = await _bloodScheduleService.GetAllSchedulesAsync();
            return Ok(schedules);
        }
    }
}
