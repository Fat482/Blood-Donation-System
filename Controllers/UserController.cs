using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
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
        /// <returns></returns>
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllUsers()
        {
            var result = await _userService.GetAllUsersAsync();
            return Ok(result);
        }

        /// <summary>
        /// Mở/khóa tài khoản người dùng.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isActive"></param>
        /// <returns></returns>
        [HttpPut("toggle-status/{id:int}")]
        public async Task<IActionResult> ToggleStatus(int id, [FromQuery] bool isActive)
        {
            var success = await _userService.ToggleUserActiveStatusAsync(id, isActive);
            if (!success)
                return NotFound("Không tìm thấy người dùng.");

            return Ok(new
            {
                success = true,
                message = isActive ? "Khôi phục tài khoản thành công." : "Xóa mềm tài khoản thành công."
            });
        }
    }
}
