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

        [HttpGet("search-comblood")]
        public IActionResult Search([FromQuery] string bloodType)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (string.IsNullOrEmpty(bloodType))
            {
                return BadRequest("Blood type is required!!!");
            }
            var result = _bloodCompatibilityService.GetBloodCompatibility(bloodType);
            if((result.CanDonateToList == null || !result.CanDonateToList.Any()) && (result.CanReceiveFromList==null || !result.CanReceiveFromList.Any()))
            {
                return NotFound("No compatible blood types found!!!");
            }
            return Ok(result);
        }
    }
}
