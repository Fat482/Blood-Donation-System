using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPut("confirm/{scheduleId}")]
        public async Task<IActionResult> ConfirmDonationSchedule(int scheduleId)
        {
            var result = await _donationService.ConfirmScheduleAsync(scheduleId);
            return result ? Ok("Đã xác nhận lịch và gửi email.") : BadRequest("Xác nhận thất bại.");
        }

        [HttpPost("health-screening")]
        public async Task<IActionResult> RecordHealthScreening([FromBody] HealthScreeningDTO dto)
        {
            var result = await _donationService.RecordHealthScreeningAsync(dto);
            return result ? Ok("Đã ghi nhận kiểm tra sức khỏe.") : BadRequest("Lỗi khi ghi nhận kiểm tra sức khỏe.");
        }

        [HttpPost("record-donation")]
        public async Task<IActionResult> RecordDonation([FromBody] RecordDonationDTO dto)
        {
            var result = await _donationService.RecordDonationAsync(dto);
            return result ? Ok("Ghi nhận thành công.") : BadRequest("Không thể ghi nhận hiến máu.");
        }
    }
}
