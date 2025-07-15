using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace DuyBranch.Controllers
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
                var result = await _donationService.ConfirmScheduleAsync(scheduleId);
                return result ? Ok("Đã xác nhận lịch và gửi email xác nhận.") : BadRequest("Không thể xác nhận lịch hiến máu.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Đã xảy ra lỗi trong quá trình xác nhận lịch: {ex.Message}");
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
                var result = await _donationService.RecordHealthScreeningAsync(dto);
                return result ? Ok("Đã ghi nhận kết quả kiểm tra sức khỏe.") : BadRequest("Ghi nhận kiểm tra sức khỏe thất bại.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi trong quá trình ghi nhận kiểm tra sức khỏe: {ex.Message}");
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
                var result = await _donationService.RecordDonationAsync(dto);
                return result ? Ok("Hiến máu đã được ghi nhận thành công.") : BadRequest("Không thể ghi nhận quá trình hiến máu.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Đã xảy ra lỗi khi ghi nhận hiến máu: {ex.Message}");
            }
        }
    }
}
