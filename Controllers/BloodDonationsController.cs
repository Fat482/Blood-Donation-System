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

        // ------------------------------------------------------------------
        // Blood Request Endpoints
        // ------------------------------------------------------------------

        /* 
         * Summary: Create a new blood request.
         * Example: POST api/blooddonations/requests
         */
        [HttpPost("requests")]
        public async Task<IActionResult> CreateRequest([FromBody] BloodRequestDTO dto)
        {
            var id = await _service.CreateBloodRequestAsync(dto);
            return CreatedAtAction(nameof(GetRequest), new { id }, new { id });
        }

        /* 
         * Summary: Retrieve a blood request by its ID.
         * Example: GET api/blooddonations/requests/1
         */
        [HttpGet("requests/{id:int}")]
        public async Task<IActionResult> GetRequest(int id)
        {
            var req = await _reqRepo.GetAsync(id);
            return req is null ? NotFound() : Ok(req);
        }

        // ------------------------------------------------------------------
        // Schedule Endpoints
        // ------------------------------------------------------------------

        /* 
         * Summary: Schedule a blood donation.
         * Example: POST api/blooddonations/schedules
         */
        [HttpPost("schedules")]
        public async Task<IActionResult> ScheduleDonation([FromBody] ScheduleDonationDTO dto)
        {
            var id = await _service.ScheduleDonationAsync(dto);
            return CreatedAtAction(nameof(GetSchedule), new { id }, new { id });
        }

        /* 
         * Summary: Retrieve a donation schedule by its ID.
         * Example: GET api/blooddonations/schedules/1
         */
        [HttpGet("schedules/{id:int}")]
        public async Task<IActionResult> GetSchedule(int id)
        {
            var sch = await _schRepo.GetAsync(id);
            return sch is null ? NotFound() : Ok(sch);
        }

        // ------------------------------------------------------------------
        // Donation Endpoints
        // ------------------------------------------------------------------

        /* 
         * Summary: Record a new blood donation.
         * Example: POST api/blooddonations/donations
         */
        [HttpPost("donations")]
        public async Task<IActionResult> RecordDonation([FromBody] RecordDonationDTO dto)
        {
            var id = await _service.RecordDonationAsync(dto);
            return CreatedAtAction(nameof(GetDonation), new { id }, new { id });
        }

        /* 
         * Summary: Retrieve a donation by its ID.
         * Example: GET api/blooddonations/donations/1
         */
        [HttpGet("donations/{id:int}")]
        public async Task<IActionResult> GetDonation(int id)
        {
            var d = await _donRepo.GetAsync(id);
            return d is null ? NotFound() : Ok(d);
        }
    }
}
