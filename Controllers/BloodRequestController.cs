using DuyBranch.Helper;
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
        private readonly IEmailService _emailService;

        public BloodRequestController(IBloodRequestService bloodRequestService, IRecipientService recipientService, IEmailService emailService)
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

        [Authorize(Roles = "Staff")]
        [HttpPost]
        public async Task<IActionResult> CreateBloodRequest([FromBody] CreateBloodRequestDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var createdRequest = await _bloodRequestService.CreateBloodRequestAsync(dto);
            if (createdRequest == null)
                return BadRequest("Failed to create blood request.");

            string subject = "Blood Request Confirmation";
            string body = $@"
                <p>Dear {createdRequest.RecipientFullName},</p>

                <p>Your blood request has been successfully submitted.</p>

                <p><strong>Details:</strong><br/>
                - Blood Type: {createdRequest.BloodType}<br/>
                - Quantity: {createdRequest.Quantity}<br/>
                - Emergency Level: {createdRequest.EmergencyLevel}<br/>
                - Status: {createdRequest.Status}<br/>
                - Request Date: {createdRequest.RequestDate:yyyy-MM-dd}</p>

                <p>Thank you.</p>
            ";
            await _emailService.SendEmailAsync(
                   createdRequest.RecipientEmail,
                   subject,
                   body
               );
            return CreatedAtAction(nameof(GetBloodRequest), new { id = createdRequest.RequestID }, createdRequest);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelBloodRequest(int id)
        {
            var result = await _bloodRequestService.CancelBloodRequestAsync(id);
            if (!result)
                return NotFound(new { message = "Blood request not found or already cancelled." });

            return Ok(new { message = "Blood request cancelled successfully." });
        }

        [Authorize(Roles = "Staff")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBloodRequestDTO dto)
        {
            var update = await _bloodRequestService.UpdateBloodRequestAsync(id, dto);
            if (update == null)
                return NotFound();
            return Ok(update);
        }

        [Authorize(Roles = "Staff")]
        [HttpPost("approve/{id}")]
        public async Task<IActionResult> ApproveBloodRequest(int id, [FromBody] ApproveBloodRequestDTO dto)
        {
            var staffId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _bloodRequestService.ApproveBloodRequestAsync(id, staffId, dto.Notes);
            if (!result) return BadRequest("Approval failed");

            return Ok("Request approved and transfusion recorded successfully");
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
            var statuses = Enum.GetNames(typeof(BloodRequestStatus));
            return Ok(statuses);
        }



        [HttpGet("emergency-level-options")]
        public IActionResult GetEmergencyLevelOptions()
        {
            var levels = Enum.GetNames(typeof(BloodRequestEmergencyLevel));
            return Ok(levels);
        }

        [HttpGet("blood-type-options")]
        public IActionResult GetBloodTypeOptions()
        {
            var types = Enum.GetValues(typeof(BloodTypeEnum))
                .Cast<BloodTypeEnum>()
                .Select(e => new
                {
                    Key = e.ToString(),
                    Value = EnumHelper.GetEnumMemberValue(e)
                });

            return Ok(types);
        }

    }
}
