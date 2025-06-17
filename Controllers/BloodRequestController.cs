using DuyBranch.Models.DTO;
using DuyBranch.Models.Enums;
using DuyBranch.Services.Implementations;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace DuyBranch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BloodRequestController : ControllerBase
    {
        private readonly IBloodRequestService _bloodRequestService;
        private readonly IRecipientService _recipientService;
        private  readonly IEmailService _emailService;

        public BloodRequestController(IBloodRequestService bloodRequestService,IRecipientService recipientService, IEmailService emailService)
        {
            _bloodRequestService = bloodRequestService;
            _recipientService = recipientService;
            _emailService = emailService;
        }

        [Authorize(Roles = "Staff")]
        [HttpGet]
        public async Task<IActionResult> GetAllBloodRequests()
        {
            var bloodRequests = await _bloodRequestService.GetAllBloodRequestsAsync();
            return Ok(bloodRequests);
        }

        [Authorize(Roles = "Staff")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBloodRequest(int id)
        {
            var dto = await _bloodRequestService.GetBloodRequestByIdAsync(id);

            if (dto == null)
                return NotFound();

            return Ok(dto);
        }

        //[Authorize(Roles = "Staff")]
        [HttpPost]
        public async Task<IActionResult> CreateBloodRequest([FromBody] CreateBloodRequestDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var createdRequest = await _bloodRequestService.CreateBloodRequestAsync(dto);
            if (createdRequest == null)
                return BadRequest("Failed to create blood request.");
            return CreatedAtAction(nameof(GetBloodRequest), new { id = createdRequest.RequestID }, createdRequest);
        }


        [Authorize(Roles = "Recipient")]
        [HttpPost("Recipient")]
        public async Task<IActionResult> CreateBloodRequestForMember( [FromBody] CreateBloodRequestForMemberDTO dto)
        {

            // 1. Lấy userId từ claim (giả sử bạn lưu ở ClaimTypes.NameIdentifier):
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId))
                return Unauthorized("Invalid token");


            // Lấy Recipient tương ứng
            var recipient = await _recipientService.GetRecipientByUserIdAsync(userId);

            if (recipient == null)
                return NotFound("Recipient not found.");

            // Tạo yêu cầu
            var created = await _bloodRequestService.CreateBloodRequestForMemberAsync(recipient.UserId, dto);

            if (created == null)
                return BadRequest("Failed to create blood request.");

            try
            {
                if (!string.IsNullOrWhiteSpace(created.RecipientEmail))
                {
                    var subject = "Xác nhận yêu cầu hiến máu";
                    var body = $@"
                <p>Xin chào {created.RecipientFullName},</p>
                <p>Yêu cầu hiến máu của bạn đã được ghi nhận lúc {DateTime.Now:HH:mm dd/MM/yyyy}.</p>
                <p>Chúng tôi sẽ xử lý và liên hệ sớm nhất.</p>
                <p>Trân trọng,<br>Hệ thống quản lý hiến máu</p>";

                    await _emailService.SendEmailAsync(created.RecipientEmail, subject, body);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi gửi email: {ex.Message}");
            }

            return Ok(created);
        }


        [Authorize(Roles = "Staff")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBloodRequest(int id)
        {
            await _bloodRequestService.DeleteBloodRequestAsync(id);
            return NoContent();
        }

        //[Authorize(Roles = "Staff")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBloodRequestDTO dto)
        {
            var update = await _bloodRequestService.UpdateBloodRequestAsync(id, dto);
            if (update == null)
                return NotFound();
            return Ok(update);
        }

        [HttpGet("recipient")]
        public async Task<IActionResult> GetRecipientAsyncByKeyword(string keyword)
        {
            var recipient = await _recipientService.GetRecipientAsyncByKeyword(keyword);
            if (recipient == null)
                return NotFound("Recipient not found.");
            
            return Ok(recipient);
        }


        [HttpGet("status-options")]
        public IActionResult GetStatusOptions()
        {
            var statuses = Enum.GetValues(typeof(BloodRequestStatus))
                .Cast<BloodRequestStatus>()
                .Select(s => new
                {
                    Value = (int)s,
                    Name = s.ToString()
                });

            return Ok(statuses);
        }

        [HttpGet("emergency-level-options")]
        public IActionResult GetEmergencyLevelOptions()
        {
            var levels = Enum.GetValues(typeof(BloodRequestEmergencyLevel))
                .Cast<BloodRequestEmergencyLevel>()
                .Select(l => new {
                    Value = (int)l,
                    Name = l.ToString()
                });

            return Ok(levels);
        }

    }
}
