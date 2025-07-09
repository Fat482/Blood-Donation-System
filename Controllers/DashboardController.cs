using DuyBranch.Models.DTO;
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



        [HttpGet("summary")]
        public async Task<ActionResult<DashboardSummaryDto>> Summary()
       => Ok(await _svc.GetSummaryAsync());

        [HttpGet("inventory")]
        public async Task<ActionResult<IEnumerable<BloodInventoryDto>>> Inventory()
            => Ok(await _svc.GetInventoryAsync());

        [HttpGet("trend")]
        public async Task<ActionResult<IEnumerable<MonthlyDonationTrendDto>>> Trend([FromQuery] int months = 6)
            => Ok(await _svc.GetMonthlyTrendAsync(months));

        [HttpGet("urgent-requests")]
        public async Task<ActionResult<IEnumerable<EmergencyRequestDto>>> Urgent([FromQuery] int take = 5)
            => Ok(await _svc.GetUrgentRequestsAsync(take));

        [HttpGet("recent-donations")]
        public async Task<ActionResult<IEnumerable<RecentDonationDto>>> Recent([FromQuery] int take = 5)
            => Ok(await _svc.GetRecentDonationsAsync(take));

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
