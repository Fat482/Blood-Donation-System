using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BloodDonationsController : ControllerBase
    {
        private readonly IBloodDonationService _service;
        private readonly IRepository<BloodRequest> _reqRepo;
        private readonly IRepository<Schedule> _schRepo;
        private readonly IRepository<DonationProcess> _donRepo;

        public BloodDonationsController(IBloodDonationService service,
                                         IRepository<BloodRequest> reqRepo,
                                         IRepository<Schedule> schRepo,
                                         IRepository<DonationProcess> donRepo)
        {
            _service = service;
            _reqRepo = reqRepo;
            _schRepo = schRepo;
            _donRepo = donRepo;
        }


        /// <summary>
        /// Creates a new blood request.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("requests")]
        public async Task<IActionResult> CreateRequest([FromBody] BloodRequestDTO dto)
        {
            var id = await _service.CreateBloodRequestAsync(dto);
            return CreatedAtAction(nameof(GetRequest), new { id }, new { id });
        }


        /// <summary>
        /// Retrieves a specific blood request by its ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("requests/{id:int}")]
        public async Task<IActionResult> GetRequest(int id)
        {
            var req = await _reqRepo.GetAsync(id);
            return req is null ? NotFound() : Ok(req);
        }

        /// <summary>
        /// Schedules a donation based on the provided details in the DTO.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("schedules")]
        public async Task<IActionResult> ScheduleDonation([FromBody] ScheduleDonationDTO dto)
        {
            var id = await _service.ScheduleDonationAsync(dto);
            return CreatedAtAction(nameof(GetSchedule), new { id }, new { id });
        }

        /// <summary>
        /// Retrieves a specific donation schedule by its ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("schedules/{id:int}")]
        public async Task<IActionResult> GetSchedule(int id)
        {
            var sch = await _schRepo.GetAsync(id);
            return sch is null ? NotFound() : Ok(sch);
        }


        /// <summary>
        /// Records a donation based on the provided details in the DTO.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("donations")]
        public async Task<IActionResult> RecordDonation([FromBody] RecordDonationDTO dto)
        {
            try
            {
                var id = await _service.RecordDonationAsync(dto);
                return CreatedAtAction(nameof(GetDonation), new { id }, new { id });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Lỗi hệ thống: " + ex.Message });
            }
        }



        /// <summary>
        /// Retrieves a specific donation record by its ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("donations/{id:int}")]
        public async Task<IActionResult> GetDonation(int id)
        {
            var d = await _donRepo.GetAsync(id);
            return d is null ? NotFound() : Ok(d);
        }
    }
}
