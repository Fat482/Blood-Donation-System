using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace BloodDonationSupportSystem.Controllers
{
    [ApiController]
    [Route("api/staff/donation")]
    public class DonationManagementController : ControllerBase
    {
        private readonly IDonationService _donationService;

        public DonationManagementController(IDonationService donationService)
        {
            _donationService = donationService;
        }

        /// <summary>
        /// Xác nhận lịch hiến máu của người hiến máu.
        /// </summary>
        /// <param name="scheduleId"></param>
        /// <returns></returns>
        [HttpPut("confirm/{scheduleId}")]
        public async Task<IActionResult> ConfirmDonationSchedule(int scheduleId)
        {
            try
            {
                // Gọi service để xác nhận lịch hiến máu
                await _donationService.ConfirmScheduleAsync(scheduleId);
                return Ok("Đã xác nhận lịch và gửi email xác nhận.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Đã xảy ra lỗi trong quá trình xác nhận lịch: {ex.Message}" });
            }
        }

        /// <summary>
        /// Ghi nhận kết quả kiểm tra sức khỏe của người hiến máu.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("health-screening")]
        public async Task<IActionResult> RecordHealthScreening([FromBody] HealthScreeningDTO dto)
        {
            try
            {
                // Gọi service để ghi nhận kết quả kiểm tra sức khỏe
                await _donationService.RecordHealthScreeningAsync(dto);
                return Ok("Đã ghi nhận kết quả kiểm tra sức khỏe.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Lỗi trong quá trình ghi nhận kiểm tra sức khỏe: {ex.Message}" });
            }
        }

        /// <summary>
        /// Ghi nhận quá trình hiến máu của người hiến máu.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("record-donation")]
        public async Task<IActionResult> RecordDonation([FromBody] RecordDonationDTO dto)
        {
            try
            {
                // Gọi service để ghi nhận quá trình hiến máu
                await _donationService.RecordDonationAsync(dto);
                return Ok("Hiến máu đã được ghi nhận thành công.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Đã xảy ra lỗi khi ghi nhận hiến máu: {ex.Message}" });
            }
        }
    }
}
