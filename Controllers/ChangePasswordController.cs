using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;

namespace BloodDonationSupportSystem.Controllers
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
        /// Gưi mã xác thực đến email hoặc số điện thoại của người dùng để thay đổi mật khẩu.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("send-reset-code")]
        public async Task<IActionResult> SendResetCode([FromBody] ChangePasswordRequestDTO dto)
        {
            try
            {
                if (dto == null || string.IsNullOrEmpty(dto.EmailOrPhone))
                {
                    return BadRequest("Thông tin yêu cầu hoặc email không được để trống!");
                }

                await _changePasswordService.SendResetCodeAsync(dto);
                return Ok(new 
                { 
                    message = "Mã xác thực đã được gửi." 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi gửi mã xác thực: {ex.Message}");
            }
        }

        /// <summary>
        /// Mã xác thực mã reset code từ email hoặc số điện thoại của người dùng.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("verify-code")]
        public async Task<IActionResult> VerifyCode([FromBody] VerifyResetCodeDTO dto)
        {
            try
            {
                if (dto == null || string.IsNullOrEmpty(dto.Code) || string.IsNullOrEmpty(dto.EmailOrPhone))
                {
                    return BadRequest("Mã xác thực hoặc email không được để trống!");
                }

                var isValid = await _changePasswordService.VerifyCodeAsync(dto);
                if (!isValid)
                {
                    return BadRequest("Mã xác thực không đúng!");
                }

                return Ok(new 
                { 
                    isValid 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi xác thực mã: {ex.Message}");
            }
        }

        /// <summary>
        /// Khởi tạo lại mật khẩu cho người dùng bằng mã xác thực và mật khẩu mới.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO dto)
        {
            try
            {
                if (dto == null || string.IsNullOrEmpty(dto.Code) || string.IsNullOrEmpty(dto.NewPassword))
                {
                    return BadRequest("Mã xác thực hoặc mật khẩu mới không được để trống!");
                }

                await _changePasswordService.ResetPasswordAsync(dto);
                return Ok(new 
                { 
                    message = "Mật khẩu đã được thay đổi." 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi đặt lại mật khẩu: {ex.Message}");
            }
        }

        /// <summary>
        /// Đôi mật khẩu hiện tại của người dùng sang mật khẩu mới.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePasswordWithCurrent([FromBody] ChangePasswordWithCurrentDTO dto)
        {
            try
            {
                if (dto == null || string.IsNullOrEmpty(dto.CurrentPassword) || string.IsNullOrEmpty(dto.NewPassword))
                {
                    return BadRequest("Mật khẩu hiện tại hoặc mật khẩu mới không được để trống!");
                }

                await _changePasswordService.ChangePasswordWithCurrentAsync(dto);
                return Ok(new
                {
                    message = "Mật khẩu đã được cập nhật thành công."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi thay đổi mật khẩu: {ex.Message}");
            }
        }
    }
}