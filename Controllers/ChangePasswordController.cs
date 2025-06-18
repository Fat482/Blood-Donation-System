using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChangePasswordController : ControllerBase
    {
        private readonly IChangePasswordService _changePasswordService;

        public ChangePasswordController(IChangePasswordService changePasswordService)
        {
            _changePasswordService = changePasswordService;
        }

        [HttpPost("send-reset-code")]
        public async Task<IActionResult> SendResetCode([FromBody] ChangePasswordRequestDTO dto)
        {
            await _changePasswordService.SendResetCodeAsync(dto);
            return Ok(new 
            { 
                message = "Mã xác thực đã được gửi." 
            });
        }

        [HttpPost("verify-code")]
        public async Task<IActionResult> VerifyCode([FromBody] VerifyResetCodeDTO dto)
        {
            var isValid = await _changePasswordService.VerifyCodeAsync(dto);
            return Ok(new 
            { 
                isValid 
            });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO dto)
        {
            await _changePasswordService.ResetPasswordAsync(dto);
            return Ok(new 
            { 
                message = "Mật khẩu đã được thay đổi." 
            });
        }
    }
}
