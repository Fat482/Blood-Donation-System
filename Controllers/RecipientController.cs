using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Services.Implementations;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BloodDonationSupportSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecipientsController : ControllerBase
    {
        private readonly IRecipientService _recipientService;
        private readonly IDonorSearchService _donorSearchService;

        public RecipientsController(IDonorSearchService donorSearchService, IRecipientService recipientService)
        {
            _donorSearchService = donorSearchService;
            _recipientService = recipientService;
        }

        /// <summary>
        /// Tìm donor phù hợp trong bán kính chỉ định.
        /// </summary>
        [HttpGet("find-matching-donors")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> FindMatchingDonors(
            [FromQuery] decimal rangeInKm,
            [FromQuery] string address,
            [FromQuery] string? bloodType = null,
            [FromQuery] string? compatibilityFilter = null)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var recipientUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Token không hợp lệ hoặc ID người dùng không tìm thấy."
                });
            }

            try
            {
                var donors = await _donorSearchService.FindMatchingDonorsAsync(
                                rangeInKm, address, bloodType, compatibilityFilter);

                return Ok(new
                {
                    success = true,
                    data = donors
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau."
                });
            }
        }

        /// <summary>
        /// Lấy danh sách tất cả người nhận máu đang hoạt động
        /// </summary>
        [HttpGet("recipient")]
        [Authorize(Roles = "Staff,Admin")]
        public async Task<IActionResult> GetAllRecipientsIsActive()
        {
            var recipients = await _recipientService.GetAllRecipientsIsActiveAsync();
            if (recipients == null || !recipients.Any())
                return NotFound("Không tìm thấy bệnh nhân");
            return Ok(recipients);
        }



    }
}
