using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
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
        /// Searches for compatible blood types based on the provided blood type.
        /// </summary>
        /// <param name="bloodType"></param>
        /// <returns></returns>
        [HttpGet("search-comblood")]
        public IActionResult Search([FromQuery] string bloodType)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (string.IsNullOrEmpty(bloodType))
            {
                return BadRequest("Yêu cầu nhóm máu!");
            }
            var result = _bloodCompatibilityService.GetBloodCompatibility(bloodType);
            if((result.CanDonateToList == null || !result.CanDonateToList.Any()) && (result.CanReceiveFromList==null || !result.CanReceiveFromList.Any()))
            {
                return NotFound("Không tìm thấy nhóm máu tương thích!");
            }
            return Ok(result);
        }
    }
}
