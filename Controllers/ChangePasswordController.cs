using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    /// <summary>
    /// Controller for handling authentication-related operations.
    /// </summary>
    public class ChangePasswordController : ControllerBase
    {
        private readonly IChangePasswordService _changePasswordService;

        public ChangePasswordController(IChangePasswordService changePasswordService)
        {
            _changePasswordService = changePasswordService;
        }

        /// <summary>
        /// Sends a reset code to the user's email for changing their password.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("send-reset-code")]
        public async Task<IActionResult> SendResetCode([FromBody] ChangePasswordRequestDTO dto)
        {
            await _changePasswordService.SendResetCodeAsync(dto);
            return Ok(new 
            { 
                message = "Mã xác thực đã được gửi." 
            });
        }

        /// <summary>
        /// Verifies the reset code sent to the user's email for changing their password.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("verify-code")]
        public async Task<IActionResult> VerifyCode([FromBody] VerifyResetCodeDTO dto)
        {
            var isValid = await _changePasswordService.VerifyCodeAsync(dto);
            return Ok(new 
            { 
                isValid 
            });
        }

        /// <summary>
        /// Resets the user's password using the provided reset code and new password.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO dto)
        {
            await _changePasswordService.ResetPasswordAsync(dto);
            return Ok(new 
            { 
                message = "Mật khẩu đã được thay đổi." 
            });
        }

        /// <summary>
        /// Changes the user's password using their current password and the new password.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePasswordWithCurrent([FromBody] ChangePasswordWithCurrentDTO dto)
        {
            await _changePasswordService.ChangePasswordWithCurrentAsync(dto);
            return Ok(new
            {
                message = "Mật khẩu đã được cập nhật thành công."
            });
        }


    }
}
