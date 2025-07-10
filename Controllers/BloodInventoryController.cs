using DuyBranch.Models.DTO;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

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
            try
            {
                var inventory = await _bloodInventoryService.GetInventoryAsync();
                return Ok(inventory);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi lấy danh sách kho máu: {ex.Message}");
            }
        }

        /// <summary>
        /// Retrieves a specific blood unit by its ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("by-blood-unit/{id}")]
        public async Task<IActionResult> GetUnit(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("ID đơn vị máu không hợp lệ!");
                }

                var unit = await _bloodInventoryService.GetByIdAsync(id);
                if (unit == null)
                {
                    return NotFound("Không tìm thấy đơn vị máu với ID này!");
                }

                return Ok(unit);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi lấy thông tin đơn vị máu: {ex.Message}");
            }
        }

        /// <summary>
        /// Retrieves all blood units of a specific blood type.
        /// </summary>
        /// <param name="bloodType"></param>
        /// <returns></returns>
        [HttpGet("by-blood-type/{bloodType}")]
        public async Task<IActionResult> GetByBloodType(string bloodType, string method)
        {
            try
            {
                if (string.IsNullOrEmpty(bloodType))
                {
                    return BadRequest("Nhóm máu không được để trống!");
                }

                var units = await _bloodInventoryService.GetByBloodTypeAsync(bloodType, method);
                return Ok(units);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi lấy danh sách đơn vị máu theo nhóm máu: {ex.Message}");
            }
        }

        /// <summary>
        /// Adds a new blood unit to the inventory.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("create-unit")]
        public async Task<IActionResult> AddUnit([FromBody] BloodUnitCreateDTO dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest("Thông tin đơn vị máu không được để trống!");
                }

                await _bloodInventoryService.AddUnitAsync(dto);
                return Ok(new
                {
                    message = "Đơn vị máu đã được thêm thành công."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi thêm đơn vị máu: {ex.Message}");
            }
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
            try
            {
                if (id <= 0)
                {
                    return BadRequest("ID đơn vị máu không hợp lệ!");
                }

                if (string.IsNullOrEmpty(status))
                {
                    return BadRequest("Trạng thái không được để trống!");
                }

                await _bloodInventoryService.UpdateStatusAsync(id, status);
                return Ok(new
                {
                    message = "Cập nhật trạng thái thành công."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi cập nhật trạng thái đơn vị máu: {ex.Message}");
            }
        }

        /// <summary>
        /// Automatically expires blood units that are past their expiration date.
        /// </summary>
        /// <returns></returns>
        [HttpPost("expire")]
        public async Task<IActionResult> AutoExpire()
        {
            try
            {
                await _bloodInventoryService.AutoExpireUnitsAsync();
                return Ok(new
                {
                    message = "Cập nhật đơn vị hết hạn thành công."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi hệ thống khi cập nhật đơn vị máu hết hạn: {ex.Message}");
            }
        }
    }
}