using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonorController : ControllerBase
    {
        private readonly IDonorService _donorService;
        public DonorController(IDonorService donorService)
        {
            _donorService = donorService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> RegisterDonor([FromBody] DonorRegisterDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _donorService.RegisterDonorAsync(dto);
            if (result)
            {
                return Ok(new { message = "Donor registered successfully." });
            }
            else
            {
                return BadRequest(new { message = "Failed to register donor. Please try again." });
            }
        }
        [HttpPost("update")]
        public async Task<IActionResult> UpdateDonor([FromBody] DonorUpdateDTO dto, [FromQuery] string email)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var kq = await _donorService.UpdateDonorAsync(email, dto);
            if (kq)
            {
                return Ok(new { message = "Donor updated successfully." });
            }
            else
            {
                return BadRequest(new { message = "Failed to update donor. Please try again." });
            }
        }
    }
}
