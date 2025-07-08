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
            try
            {
                await _staffService.RegisterStaffAsync(dto);
                return Ok(new
                {
                    success = true,
                    message = "Đăng ký nhân viên thành công!"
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
            if (template == null) return NotFound("Template không tồn tại");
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
            if (template == null) return NotFound("Template không tồn tại");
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
            return Ok("Đã tạo template thành công");
        }
        /// <summary>
        /// Updates an existing email template by its name for staff members.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("update-template/{name}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> UpdateTemplate([FromRoute] string name, [FromBody] UpdateEmailTempDTO dto)
        {
            var success = await _emailTempService.UpdateEmailAsync(dto, name);
            if (!success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Không tìm thấy template."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Cập nhật template thành công."
            });
        }

        /// <summary>
        /// Deletes an email template by its ID for staff members.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("delete-template/{id:int}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> DeleteTemplate([FromRoute] int id)
        {
            var deleted = await _emailTempService.DeleteEmailAsync(id);
            if (!deleted)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Không tìm thấy template."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Xóa template thành công."
            });
        }

        /// <summary>
        /// Retrieves all staff members in the system.
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-all-staffs")]
        [Authorize(Roles = "Staff")]
        [Authorize(Policy ="AdminOnly")]
        public async Task<IActionResult> GetAllStaffs()
        {
            var staffs = await _staffService.GetAllStaffAsync();
            if (staffs == null || !staffs.Any())
            {
                return NotFound("Không có nhân viên nào trong hệ thống.");
            }
            return Ok(staffs);
        }
    }
}
