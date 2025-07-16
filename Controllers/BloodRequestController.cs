using DuyBranch.Helper;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Enums;
using DuyBranch.Repositories.Interfaces;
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
        /// tìm tất cả bloodrequest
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
        /// Tạo yêu cầu máu cho User
        /// </summary>
        [Authorize(Roles = "Staff")]
        [HttpPost]
        public async Task<IActionResult> CreateBloodRequest([FromBody] CreateBloodRequestDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Lấy staffId từ token
            var staffIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (staffIdClaim == null)
                return Unauthorized();

            int staffId = int.Parse(staffIdClaim.Value);

            // Truyền staffId vào service
            var createdRequest = await _bloodRequestService.CreateBloodRequestAsync(dto, staffId);
            if (createdRequest == null)
                return BadRequest("Failed to create blood request.");

            string subject = "Blood Request Confirmation";
            string body = $@"
                <p>Kính gửi {createdRequest.RecipientFullName},</p>

                <p>Yêu cầu máu của bạn đã được gửi thành công.</p>

                <p><strong>Details:</strong><br/>
                - Nhóm máu: {createdRequest.BloodType}<br/>
                - Số lượng: {createdRequest.Quantity}<br/>
                - Mức độ khẩn cấp: {createdRequest.EmergencyLevel}<br/>
                - Trạng thái: {createdRequest.Status}<br/>
                - Ngày gửi yêu cầu: {createdRequest.RequestDate:yyyy-MM-dd}</p>

                <p>Cám ơn.</p>
            ";
            await _emailService.SendEmailAsync(
                   createdRequest.RecipientEmail,
                   subject,
                   body
               );
            return Ok(createdRequest);
        }

        /// <summary>
        /// Chức năng delete: dùng để cancel 1 đơn yêu cầu máu
        /// </summary>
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
        [Authorize(Roles = "Staff, Admin")]
        [HttpPost("approve/{id}")]
        public async Task<IActionResult> ApproveBloodRequest(int id, [FromQuery] ApproveBloodRequestDTO dto)
        {
            var staffId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            //var result = await _bloodRequestService.ApproveBloodRequestAsync(id, staffId, dto.Status, dto.Notes);
            //if (!result) return BadRequest("Approval failed");

            //return Ok("Request approved and transfusion recorded successfully");
            var (success, message) = await _bloodRequestService.ApproveBloodRequestAsync(id, staffId, dto.Status, dto.Notes);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        /// <summary>
        /// Tìm kiếm recipient bằng keyword email hoặc fullname
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        [HttpGet("recipient-search")]
        public async Task<IActionResult> GetRecipientAsyncByKeyword(string keyword)
        {
            var recipient = await _recipientService.GetRecipientAsyncByKeyword(keyword);
            if (recipient == null)
                return NotFound("Recipient not found.");

            return Ok(recipient);
        }


        /// <summary>
        /// Tạo yêu cầu máu khẩn cấp cho người chưa có tài khoản (bởi nhân viên).
        /// </summary>
        [HttpPost("emergency")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> CreateEmergencyRequest([FromBody] CreateEmergencyBloodRequestDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Lấy staffId từ token
            var staffIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (staffIdClaim == null)
                return Unauthorized();

            int staffId = int.Parse(staffIdClaim.Value);

            try
            {
                // Gọi service để tạo yêu cầu khẩn cấp
                var created = await _bloodRequestService.CreateEmergencyBloodRequestAsync(dto, staffId);
                if (created == null)
                    return BadRequest("Không thể tạo yêu cầu khẩn cấp.");

                return Ok(created);
            }
            catch (InvalidOperationException ex)
            {
                // Xử lý lỗi do email/SĐT trùng
                return BadRequest(new { message = ex.Message });
            }

        }

        /// <summary>
        /// Lấy danh sách request đang xử lí sắp xếp theo mức độ khẩn cấp
        /// </summary>
        [HttpGet("pending")]
        [Authorize(Roles = "Staff,Admin")]
        public async Task<IActionResult> GetPendingRequests()
        {
            var requests = await _bloodRequestService.GetPendingRequestsSortedAsync();
            return Ok(requests);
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
