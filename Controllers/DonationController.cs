using System.Security.Claims;
using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonationController : ControllerBase
    {
        private readonly IDonationService _donationService;
        public DonationController(IDonationService donationService)
        {
            _donationService = donationService;
        }

        [Authorize]
        [HttpGet("reminder")] // Removed unused route parameter 'userId'  
        public async Task<ActionResult<DonationReminderDTO>> CheckDonationReminder()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; 
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int parsedUserId))
            {
                return BadRequest("Invalid user ID.");
            }
            try
            {
                var reminder = await _donationService.CheckDonationReminderAsync(parsedUserId);
                return Ok(reminder);
            }
            catch (Exception ex)
            {
                // Log the exception (not shown here)  
                return StatusCode(500, "An error occurred while checking donation reminder.");
            }
        }
    }

}
