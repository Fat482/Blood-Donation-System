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
        [HttpGet]
        public async Task<IActionResult> GetAllBloodTransfusions()
        {
            var transfusions = await _bloodTransfusionService.GetAllBloodTransfusionsAsync();
            return Ok(transfusions);
        }
        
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
