using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecipientController : ControllerBase
    {
        private readonly IRecipientService _recipientService;
        private readonly IDonorSearchService _donorSearchService;
        public RecipientController(IRecipientService recipientService, IDonorSearchService donorSearchService)
        {
            _recipientService = recipientService;
            _donorSearchService = donorSearchService;
        }
        /// <summary>
        /// Registers a new recipient in the system.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> RegisterRecipient([FromBody] RecipientRegisterDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var errorDetails = ModelState
                    .Where(e => e.Value.Errors.Any())
                    .Select(e => new {
                        Field = e.Key,
                        Errors = e.Value.Errors.Select(err => err.ErrorMessage)
                    });

                return BadRequest(new { message = "Validation failed", errors = errorDetails });
            }
            var result = await _recipientService.RegisterRecipientAsync(dto);
            if (result)
            {
                return Ok(new { message = "Recipient registered successfully." });
            }
            else
            {
                return BadRequest(new { message = "Failed to register recipient. Please try again!!!!" });
            }

        }

        /// <summary>
        /// Finds matching donors within a specified range for the authenticated recipient.
        /// </summary>
        /// <param name="rangeInKm"></param>
        /// <returns></returns>
        [HttpGet("find-matching-donors")]
        [Authorize(Roles = "Recipient")]
        public async Task<IActionResult> FindMatchingDonors([FromQuery] decimal rangeInKm)
        {
            var recipientUserId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (recipientUserId == null || !int.TryParse(recipientUserId.Value, out int userId))
            {
                return Unauthorized(new { message = "Invalid token or user ID not found." });
            }
            var result = await _donorSearchService.FindMatchingDonorsAsync(userId, rangeInKm);
            return Ok(result);
        }
    }
}
