using DuyBranch.Models.DTO;
using DuyBranch.Services.Implementations;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DuyBranch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BloodRequestController : ControllerBase
    {
        private readonly IBloodRequestService _bloodRequestService;
        private readonly IRecipientService _recipientService;

        public BloodRequestController(IBloodRequestService bloodRequestService,IRecipientService recipientService)
        {
            _bloodRequestService = bloodRequestService;
            _recipientService = recipientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBloodRequests()
        {
            var bloodRequests = await _bloodRequestService.GetAllBloodRequestsAsync();
            return Ok(bloodRequests);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBloodRequest(int id)
        {
            var dto = await _bloodRequestService.GetBloodRequestByIdAsync(id);

            if (dto == null)
                return NotFound();

            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBloodRequest([FromBody] BloodRequestDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var createdRequest = await _bloodRequestService.CreateBloodRequestAsync(dto);
            if (createdRequest == null)
                return BadRequest("Failed to create blood request.");
            return CreatedAtAction(nameof(GetBloodRequest), new { id = createdRequest.RequestID }, createdRequest);
        }
        [HttpPost("member")]
        //[Authorize(Roles = "Member")]
        public async Task<IActionResult> CreateBloodRequestForMember(int id, [FromBody] CreateBloodRequestForMemberDTO dto)
        {
            // Lấy UserId từ token
            //var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            //if (!int.TryParse(userIdString, out int userId))
            //{
            //    return Unauthorized("User ID is invalid.");
            //}

            // Lấy Recipient tương ứng
            var recipient = await _recipientService.GetRecipientByUserIdAsync(id);

            if (recipient == null)
                return NotFound("Recipient not found.");

            // Tạo yêu cầu
            var created = await _bloodRequestService.CreateBloodRequestForMemberAsync(recipient.UserId, dto);

            if (created == null)
                return BadRequest("Failed to create blood request.");

            return Ok(created);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBloodRequest(int id)
        {
            await _bloodRequestService.DeleteBloodRequestAsync(id);
            return NoContent();
        }

       
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBloodRequestDTO dto)
        {
            var update = await _bloodRequestService.UpdateBloodRequestAsync(id, dto);
            if (update == null)
                return NotFound();
            return Ok(update);
        }

    }
}
