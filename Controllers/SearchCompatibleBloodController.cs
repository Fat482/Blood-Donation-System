using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSupportSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchCompatibleBloodController : ControllerBase
    {
        private readonly IBloodCompatibilityService _bloodCompatibilityService;
        public SearchCompatibleBloodController(IBloodCompatibilityService bloodCompatibilityService)
        {
            _bloodCompatibilityService = bloodCompatibilityService;
        }


        /// <summary>
        /// Tìm kiếm nhóm máu tương thích dựa trên nhóm máu đã cho.
        /// </summary>
        /// <param name="bloodType"></param>
        /// <returns></returns>
        [HttpGet("search-comblood")]
        public IActionResult Search([FromQuery] string bloodType)
        {
            // Kiểm tra input hợp lệ
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(bloodType))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Blood type là bắt buộc."
                });
            }

            // Gọi service để lấy dữ liệu
            var result = _bloodCompatibilityService.GetBloodCompatibility(bloodType);

            // Không tìm thấy nhóm máu tương thích
            if ((result.CanDonateToList == null || !result.CanDonateToList.Any()) &&
                (result.CanReceiveFromList == null || !result.CanReceiveFromList.Any()))
            {
                return NotFound(new
                {
                    success = false,
                    message = "Không tìm thấy nhóm máu tương thích."
                });
            }

            // Trả về dữ liệu thành công
            return Ok(new
            {
                success = true,
                data = result
            });
        }

    }
}
