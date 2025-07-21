using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSupportSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BloodTransfusionController : ControllerBase
    {
        private readonly IBloodTransfusionService _bloodTransfusionService;
        public BloodTransfusionController(IBloodTransfusionService bloodTransfusionService)
        {
            _bloodTransfusionService = bloodTransfusionService;
        }

        /// <summary>
        /// Lấy danh sách tất cả các lần truyền máu, bao gồm thông tin về đơn vị máu và người nhận.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllBloodTransfusions()
        {
            var transfusions = await _bloodTransfusionService.GetAllBloodTransfusionsAsync();
            return Ok(transfusions);
        }

        /// <summary>
        /// Lấy thông tin truyền máu theo ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBloodTransfusionById(int id)
        {
            var transfusion = await _bloodTransfusionService.GetBloodTransfusionByIdAsync(id);
            if (transfusion == null)
            {
                return NotFound();
            }
            return Ok(transfusion);
        }
    }
}
