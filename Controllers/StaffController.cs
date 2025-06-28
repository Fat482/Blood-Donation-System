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
        [HttpPost("register")]
        public async Task<IActionResult> RegisterStaffAsync([FromBody] StaffRegisterDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("Invalid data.");
            }
            var result = await _staffService.RegisterStaffAsync(dto);
            if (result)
            {
                return Ok("Staff registered successfully.");
            }
            else
            {
                return BadRequest("Email already exists or registration failed.");
            }
        }
        [HttpGet("get-templates")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> GetAllTemplates()
        {
            var templates = await _emailTempService.GetAllAsync();
            return Ok(templates);
        }
        [HttpGet("get-template/{id:int}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> GetTemplateById([FromRoute] int id)
        {
            var template = await _emailTempService.GetByIdAsync(id);
            if (template == null) return NotFound();
            return Ok(template);
        }
        [HttpGet("get-template/by-name/{name}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> GetTemplateByName([FromRoute] string name)
        {
            var template = await _emailTempService.GetByNameAsync(name);
            if (template == null) return NotFound();
            return Ok(template);
        }
        [HttpPost("create-template")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> CreateTemplate([FromBody] CreateEmailTempDTO dto)
        {
            var created = await _emailTempService.AddEmailAsync(dto);
            return Ok(created);
        }
        [HttpPut("update-template/{name}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> UpdateTemplate ([FromRoute]string name, [FromBody] UpdateEmailTempDTO dto)
        {
            var success = await _emailTempService.UpdateEmailAsync(dto, name);
            if (!success) return BadRequest("Template not found");
            return Ok("Update successfully");
        }
        [HttpDelete("delete-template/{id:int}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> DeleteTemplate ([FromRoute]int id)
        {
            var deleted = await _emailTempService.DeleteEmailAsync(id);
            if(!deleted) return BadRequest("Template not found!!!");
            return Ok("Deleted!!!");
        }
    }
}
