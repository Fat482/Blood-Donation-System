using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService _staffService;
        public StaffController(IStaffService staffService)
        {
            _staffService = staffService;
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
    }
}
