using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Staff")]
    public class BloodInventoryController : ControllerBase
    {
        private readonly IBloodInventoryService _bloodInventoryService;
        public BloodInventoryController(IBloodInventoryService bloodInventoryService)
        {
            _bloodInventoryService = bloodInventoryService;
        }

        /// <summary>
        /// Retrieves the current blood inventory, including all blood units and their statuses.
        /// </summary>
        /// <returns></returns>

        [HttpGet("inventory")]
        public async Task<IActionResult> GetBloodInventory()
        {
            var inventory = await _bloodInventoryService.GetInventoryAsync();
            return Ok(inventory);
        }


        /// <summary>
        /// Retrieves a specific blood unit by its ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("by-blood-unit/{id}")]
        public async Task<IActionResult> GetUnit(int id)
        {
            var unit = await _bloodInventoryService.GetByIdAsync(id);
            if (unit == null) return NotFound();
            return Ok(unit);
        }

        /// <summary>
        /// Retrieves all blood units of a specific blood type.
        /// </summary>
        /// <param name="bloodType"></param>
        /// <returns></returns>
        [HttpGet("by-blood-type/{bloodType}")]
        public async Task<IActionResult> GetByBloodType(string bloodType, string method)
        {
            var units = await _bloodInventoryService.GetByBloodTypeAsync(bloodType, method);
            return Ok(units);
        }


        /// <summary>
        /// Adds a new blood unit to the inventory.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddUnit([FromBody] BloodUnitCreateDTO dto)
        {
            await _bloodInventoryService.AddUnitAsync(dto);
            return Ok(new 
            { 
                message = "Đơn vị máu đã được thêm thành công." 
            });
        }

        /// <summary>
        /// Updates the status of a specific blood unit by its ID.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromQuery] string status)
        {
            await _bloodInventoryService.UpdateStatusAsync(id, status);
            return Ok(new 
            { 
                message = "Cập nhật trạng thái thành công." 
            });
        }

        /// <summary>
        /// Automatically expires blood units that are past their expiration date.
        /// </summary>
        /// <returns></returns>
        [HttpPost("expire")]
        public async Task<IActionResult> AutoExpire()
        {
            await _bloodInventoryService.AutoExpireUnitsAsync();
            return Ok(new 
            { 
                message = "Cập nhật đơn vị hết hạn thành công." 
            });
        }

    }
}
