using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BloodDonationSupportSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;

        public AuthController(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }

        /// <summary>
        /// Đăng nhập người dùng và trả về JWT token.
        /// </summary>
        /// <param name="loginDTO"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDTO>> Login(LoginDTO loginDTO)
        {
            try
            {
                if (loginDTO == null)
                {
                    return BadRequest("Thông tin đăng nhập không được để trống!");
                }

                var result = await _jwtService.AuthenticateAsync(loginDTO);
                if (result == null)
                {
                    return Unauthorized("Tên đăng nhập hoặc mật khẩu không đúng!");
                }

                return Ok(result); 
            }
            catch (SecurityTokenException ex)
            {
                return StatusCode(500, $"Lỗi xác thực token: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi đăng nhập: {ex.Message}");
            }
        }

        /// <summary>
        /// Đăng xuất người dùng và hủy hiệu lực token.
        /// </summary>
        /// <param name="logoutService"></param>
        /// <returns></returns>
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromServices] ILogoutService logoutService)
        {
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

                if (string.IsNullOrEmpty(token))
                {
                    return BadRequest("Không tìm thấy token trong yêu cầu!");
                }

                await logoutService.InvalidateTokenAsync(token);
                return Ok(new { message = "Đăng xuất thành công" });
            }
            catch (SecurityTokenException ex)
            {
                return StatusCode(500, $"Lỗi xử lý token khi đăng xuất: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi đăng xuất: {ex.Message}");
            }
        }
    }
}
