using System.Web.Http.ModelBinding;
using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly IBloodScheduleService _bloodScheduleService;

        public ScheduleController(IBloodScheduleService bloodScheduleService)
        {
            _bloodScheduleService = bloodScheduleService;
        }
        /// <summary>
        /// Registers a blood donation or transfusion schedule for a user (donor or recipient).
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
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
    }
}
