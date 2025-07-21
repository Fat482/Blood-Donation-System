using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSupportSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegisterController : ControllerBase
    {
        private readonly IRegisterService _registerService;

        public RegisterController(IRegisterService registerService)
        {
            _registerService = registerService;
        }

        /// <summary>
        /// Đăng ký người nhận máu mới với thông tin cá nhân và yêu cầu máu.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> RegisterRecipient([FromBody] UserRegisterDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                                       .SelectMany(v => v.Errors)
                                       .Select(e => e.ErrorMessage);

                return BadRequest(new
                {
                    success = false,
                    message = "Dữ liệu không hợp lệ.",
                    errors
                });
            }

            try
            {
                await _registerService.RegisterUserAsync(dto);

                return Ok(new
                {
                    success = true,
                    message = "Đăng ký tài khoản thành công!"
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

    }
}
