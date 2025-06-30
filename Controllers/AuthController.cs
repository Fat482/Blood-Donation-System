using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.IdentityModel.Tokens;

namespace DuyBranch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthController"/> class.
        /// </summary>
        /// <param name="jwtService"></param>
        public AuthController(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }
        /// <summary>
        /// Handles user login and returns a JWT token if successful.
        /// </summary>
        /// <param name="loginDTO"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDTO>> Login(LoginDTO loginDTO)
        {
            var result = await _jwtService.AuthenticateAsync(loginDTO);
            if (result == null)
            {
                return Unauthorized("Invalid credentials");
            }

            return Ok(result);
        }

        /// <summary>
        /// Logs out the user by invalidating the JWT token.
        /// </summary>
        /// <param name="logoutService"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromServices] ILogoutService logoutService)
        {
            var token = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

            if (string.IsNullOrEmpty(token))
                return BadRequest("No token provided");

            await logoutService.InvalidateTokenAsync(token);
            return Ok(new { message = "Logged out successfully" });
        }


    }
}
