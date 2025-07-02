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

        /// <summary>
        /// Get all blood requests for staff
        /// </summary>
        /// <returns></returns>
        //[Authorize(Roles = "Staff")]
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllBloodRequests()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.IsInRole("Staff") || User.IsInRole("Admin") ? "Staff" : "Member";

            var bloodRequests = await _bloodRequestService.GetAllBloodRequestsAsync(userId, role);
            return Ok(bloodRequests);
        }

        /// <summary>
        /// Get a specific blood request by ID for staff
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "Staff")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBloodRequest(int id)
        {
            var dto = await _bloodRequestService.GetBloodRequestByIdAsync(id);

            if (dto == null)
                return NotFound();

            return Ok(dto);
        }

        /// <summary>
        /// Create a new blood request for staff
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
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



        /// <summary>
        /// Delete a blood request by ID for staff
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize(Roles = "Staff")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelBloodRequest(int id)
        {
            var result = await _bloodRequestService.CancelBloodRequestAsync(id);
            if (!result)
                return NotFound(new { message = "Blood request not found or already cancelled." });

            return Ok(new { message = "Blood request cancelled successfully." });
        }

        /// <summary>
        /// Update a blood request by ID for staff
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [Authorize(Roles = "Staff")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBloodRequestDTO dto)
        {
            var update = await _bloodRequestService.UpdateBloodRequestAsync(id, dto);
            if (update == null)
                return NotFound();
            return Ok(update);
        }

        ///   /// <summary>
        /// Approve a blood request and record the transfusion for staff
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        [Authorize(Roles = "Staff")]
        [HttpPost("approve/{id}")]
        public async Task<IActionResult> ApproveBloodRequest(int id, [FromQuery] ApproveBloodRequestDTO dto)
        {
            var staffId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _bloodRequestService.ApproveBloodRequestAsync(id, staffId, dto.Status, dto.Notes);
            if (!result) return BadRequest("Approval failed");

            return Ok("Request approved and transfusion recorded successfully");
        }


        /// <summary>
        /// Get recipient information by keyword for staff
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        [HttpGet("recipient")]
        public async Task<IActionResult> GetRecipientAsyncByKeyword(string keyword)
        {
            var recipient = await _recipientService.GetRecipientAsyncByKeyword(keyword);
            if (recipient == null)
                return NotFound("Recipient not found.");

            return Ok(recipient);
        }

        /// <summary>
        /// Get all emergency level options for blood requests
        /// </summary>
        /// <returns></returns>
        [HttpGet("emergency-level-options")]
        public IActionResult GetEmergencyLevelOptions()
        {
            var levels = Enum.GetNames(typeof(BloodRequestEmergencyLevel));
            return Ok(levels);
        }

        /// <summary>
        /// Get all blood type options for blood requests
        /// </summary>
        /// <returns></returns>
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

        /// <summary>
        /// Get al blood request approval status options
        /// </summary>
        /// <returns></returns>
        [HttpGet("approval-status-options")]
        public IActionResult GetApprovalStatusOptions()
        {
            var options = Enum.GetNames(typeof(BloodRequestApprovalStatusEnum));
            return Ok(options); // ["Approved", "Rejected"]
        }

    }
}
