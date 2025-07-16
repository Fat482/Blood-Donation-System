using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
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
        /// Retrieves all blood transfusions, including details about the blood units and recipients.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllBloodTransfusions()
        {
            var transfusions = await _bloodTransfusionService.GetAllBloodTransfusionsAsync();
            return Ok(transfusions);
        }

        /// <summary>
        /// Retrieves a specific blood transfusion by its ID, including details about the blood unit and recipient.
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
