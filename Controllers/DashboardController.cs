using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DuyBranch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _svc;
        public DashboardController(IDashboardService svc) => _svc = svc;

        /
        /// <summary>
        /// Retrieves the total number of donations grouped by month for a specific year.
        /// </summary>
        /// <param name="year"></param>
        /// <returns></returns>
        [HttpGet("donations")]
        public async Task<IActionResult> GetDonationsByMonth([FromQuery] int year)
            => Ok(await _svc.GetDonationsByMonthAsync(year));


        /// <summary>
        /// Retrieves the inventory of blood units, optionally filtered by area.
        /// </summary>
        /// <param name="area"></param>
        /// <returns></returns>
        [HttpGet("inventory")]
        public async Task<IActionResult> GetInventory([FromQuery] string? area)
            => Ok(await _svc.GetInventoryByAreaAsync(area));


        /// <summary>
        /// Exports the donations data to an Excel file for a specified date range.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        [HttpGet("reports/donations")]
        public async Task<IActionResult> ExportDonationsExcel([FromQuery] DateOnly from,
                                                              [FromQuery] DateOnly to)
        {
            var file = await _svc.ExportDonationsExcelAsync(from, to);
            return File(file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Donations_{from}_{to}.xlsx");
        }
    }
}
