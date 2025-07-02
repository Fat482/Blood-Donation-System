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

        /* 
         * Summary: Get the total number of donations for each month in a given year.
         * Example: GET api/dashboard/donations?year=2025
         */
        [HttpGet("donations")]
        public async Task<IActionResult> GetDonationsByMonth([FromQuery] int year)
            => Ok(await _svc.GetDonationsByMonthAsync(year));

        /* 
         * Summary: Get the blood inventory data for a specific area (e.g., HCM).
         * Example: GET api/dashboard/inventory?area=HCM
         */
        [HttpGet("inventory")]
        public async Task<IActionResult> GetInventory([FromQuery] string? area)
            => Ok(await _svc.GetInventoryByAreaAsync(area));

        /* 
         * Summary: Export a report of donations between two dates to an Excel file.
         * Example: GET api/dashboard/reports/donations?from=2025-01-01&to=2025-12-31
         */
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
