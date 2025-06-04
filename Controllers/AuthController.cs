using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace DuyBranch.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    //public class AuthController : ControllerBase
    //{
    //    private readonly IAuthService _authService;

    //    public AuthController(IAuthService authService)
    //    {
    //        _authService = authService;
    //    }

    //    [HttpPost("login")]
    //    public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
    //    {
    //        if (!ModelState.IsValid)
    //        {
    //            return BadRequest(ModelState);
    //        }

    //        var result = await _authService.LoginAsync(loginDTO);
    //        if (!result.Success)
    //        {
    //            return Unauthorized(result.Message);
    //        }

    //        return Ok(result);
    //    }
    //}
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.LoginAsync(loginDTO);
            if (!result.Success)
            {
                return Unauthorized(result.Message);
            }

            // Store user data in session
            HttpContext.Session.SetInt32("UserID", result.UserID);
            HttpContext.Session.SetString("FullName", result.FullName ?? string.Empty);
            HttpContext.Session.SetString("Email", result.Email ?? string.Empty);
            HttpContext.Session.SetString("IsAuthenticated", "true");

            return Ok(result);
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { Message = "Logged out successfully." });
        }
    }
}
