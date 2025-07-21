using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSupportSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Lấy tất cả người dùng trong hệ thống.
        /// </summary>
        [HttpGet("get-all")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var result = await _userService.GetAllUsersAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi lấy danh sách người dùng: {ex.Message}");
            }
        }

        /// <summary>
        /// Mở/khóa tài khoản người dùng.
        /// </summary>
        [HttpPut("toggle-status/{id:int}")]
        [Authorize(Roles = "Donor,Recipient,Staff")]
        public async Task<IActionResult> ToggleStatus(int id, [FromQuery] bool isActive)
        {
            try
            {
                var success = await _userService.ToggleUserActiveStatusAsync(id, isActive);
                if (!success)
                    return NotFound("Không tìm thấy người dùng.");

                return Ok(new
                {
                    success = true,
                    message = isActive
                        ? "Khôi phục tài khoản thành công."
                        : "Xóa tài khoản thành công."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi thay đổi trạng thái tài khoản: {ex.Message}");
            }
        }
    }
}