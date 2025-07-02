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
                return BadRequest(ModelState);
            }
            var result = await _recipientService.RegisterRecipientAsync(dto);
            if (result)
            {
                return Ok(new { message = "Đăng kí người nhận máu thành công." });
            }
            else
            {
                return BadRequest(new { message = "Đăng kí người nhận máu thất bại. Vui lòng thử lại." });
            }

        }

        /// <summary>
        /// Finds matching donors within a specified range for the authenticated recipient.
        /// </summary>
        /// <param name="rangeInKm"></param>
        /// <returns></returns>
        [HttpGet("find-matching-donors")]
        [Authorize(Roles = "Recipient,Staff")]
        public async Task<IActionResult> FindMatchingDonors([FromQuery] decimal rangeInKm, [FromQuery] string address, [FromQuery] string? bloodType = null)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userId == null || !int.TryParse(userId.Value, out int recipientUserId))
            {
                return Unauthorized(new { message = "Token không hợp lệ hoặc ID người dùng không tìm thấy." });
            }
            var result = await _donorSearchService.FindMatchingDonorsAsync(recipientUserId, rangeInKm, address, User, bloodType);
            return Ok(result);
        }
    }
}
