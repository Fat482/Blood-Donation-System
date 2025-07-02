using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService _staffService;
        private readonly IEmailTempService _emailTempService;
        public StaffController(IStaffService staffService, IEmailTempService emailTempService)
        {
            _staffService = staffService;
            _emailTempService = emailTempService;
        }
        /// <summary>
        /// Registers a new staff member in the system.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> RegisterStaffAsync([FromBody] StaffRegisterDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("Dữ liệu không hợp lệ.");
            }
            var result = await _staffService.RegisterStaffAsync(dto);
            if (result)
            {
                return Ok("Đăng kí nhân viên thành công.");
            }
            else
            {
                return BadRequest("Email đã tồn tại hoặc đăng kí thất bại.");
            }
        }
        /// <summary>
        /// Retrieves all email templates for staff members.
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-templates")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> GetAllTemplates()
        {
            var templates = await _emailTempService.GetAllAsync();
            return Ok(templates);
        }
        /// <summary>
        /// Retrieves a specific email template by its ID for staff members.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("get-template/{id:int}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> GetTemplateById([FromRoute] int id)
        {
            var template = await _emailTempService.GetByIdAsync(id);
            if (template == null) return NotFound();
            return Ok(template);
        }
        /// <summary>
        /// Retrieves a specific email template by its name for staff members.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpGet("get-template/by-name/{name}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> GetTemplateByName([FromRoute] string name)
        {
            var template = await _emailTempService.GetByNameAsync(name);
            if (template == null) return NotFound();
            return Ok(template);
        }
        /// <summary>
        /// Creates a new email template for staff members.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("create-template")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> CreateTemplate([FromBody] CreateEmailTempDTO dto)
        {
            var created = await _emailTempService.AddEmailAsync(dto);
            return Ok(created);
        }
        /// <summary>
        /// Updates an existing email template by its name for staff members.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("update-template/{name}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> UpdateTemplate ([FromRoute]string name, [FromBody] UpdateEmailTempDTO dto)
        {
            var success = await _emailTempService.UpdateEmailAsync(dto, name);
            if (!success) return BadRequest("Không tìm thấy mẫu");
            return Ok("Cập nhật thành công");
        }
        /// <summary>
        /// Deletes an email template by its ID for staff members.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("delete-template/{id:int}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> DeleteTemplate ([FromRoute]int id)
        {
            var deleted = await _emailTempService.DeleteEmailAsync(id);
            if(!deleted) return BadRequest("Không tìm thấy mẫu");
            return Ok("Đã xóa!");
        }
    }
}
