using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecipientsController : ControllerBase
    {
        private readonly IRecipientService _recipientService;
        private readonly IDonorSearchService _donorSearchService;

        public RecipientsController(
            IRecipientService recipientService,
            IDonorSearchService donorSearchService)
        {
            _recipientService = recipientService;
            _donorSearchService = donorSearchService;
        }

        /// <summary>
        /// Đăng ký người nhận máu mới với thông tin cá nhân và yêu cầu máu.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> RegisterRecipient([FromBody] RecipientRegisterDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                                       .SelectMany(v => v.Errors)
                                       .Select(e => e.ErrorMessage);

                return BadRequest(new
                {
                    success = false,
                    message = "Dữ liệu không hợp lệ.",
                    errors
                });
            }

            try
            {
                await _recipientService.RegisterRecipientAsync(dto);

                return Ok(new
                {
                    success = true,
                    message = "Đăng ký người nhận máu thành công!"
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
        /// Tìm donor phù hợp trong bán kính chỉ định cho recipient đang đăng nhập.
        /// </summary>
        [HttpGet("find-matching-donors")]
        [Authorize(Roles = "Recipient,Staff")]
        public async Task<IActionResult> FindMatchingDonors(
            [FromQuery] decimal rangeInKm,
            [FromQuery] string address,
            [FromQuery] string? bloodType = null)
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
                                recipientUserId, rangeInKm, address, User, bloodType);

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

     

    }
}
