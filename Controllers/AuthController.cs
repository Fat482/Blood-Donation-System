using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController: ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var result = await _authService.ValidateUserAsync(dto);
            if (result == null || !result.IsValid )
            {
                return Unauthorized(new { message = "Invalid email or password." });

            }
            return Ok(new
            {
                message = "Login successful",
                role = result.Role,
                id = result.Id
            });
        }
    }
}
